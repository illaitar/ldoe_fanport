// LoadIl2CppSymbols.java — Fast one-time Ghidra headless symbol & GOT-RELRO loader for libil2cpp.so
// Args:
//   args[0]: path to vma_functions.tsv  (vma_hex \t len_hex \t safe_name \t asm \t sig)
//   args[1]: path to data_strings.tsv   (vma_hex \t idx \t safe_label \t raw_str)
//   args[2]: path to got_aliases.tsv    (got_vma_hex \t target_vma_hex \t safe_label) [optional]

import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.address.AddressSet;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.FunctionManager;
import ghidra.program.model.mem.MemoryBlock;
import ghidra.program.model.symbol.SourceType;
import ghidra.program.model.symbol.SymbolTable;

import java.io.BufferedReader;
import java.io.FileReader;

public class LoadIl2CppSymbols extends GhidraScript {

    private Address vmaToAddr(long imageBaseOffset, long vma) {
        return currentProgram.getAddressFactory().getDefaultAddressSpace().getAddress(imageBaseOffset + vma);
    }

    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        if (args.length < 2) {
            throw new IllegalArgumentException("Usage: LoadIl2CppSymbols.java <vma_functions.tsv> <data_strings.tsv> [got_aliases.tsv]");
        }

        long baseOff = currentProgram.getImageBase().getOffset();
        println("LoadIl2CppSymbols: ImageBase = 0x" + Long.toHexString(baseOff));

        // Mark GNU_RELRO blocks (.got, .data.rel.ro) read-only so Decompiler constant-folds GOT pointers!
        for (MemoryBlock blk : currentProgram.getMemory().getBlocks()) {
            String bn = blk.getName();
            if (bn.equals(".got") || bn.equals(".data.rel.ro") || bn.equals(".got.plt")) {
                if (blk.isWrite()) {
                    blk.setWrite(false);
                    println("Marked memory block read-only for constant folding: " + bn);
                }
            }
        }

        SymbolTable symTable = currentProgram.getSymbolTable();
        FunctionManager funcMgr = currentProgram.getFunctionManager();

        // 1. Load IL2CPP functions (create lightweight 1-byte stubs or labels so BL targets resolve by name!)
        int fnLoaded = 0;
        int fnExisting = 0;
        int fnErrors = 0;
        try (BufferedReader br = new BufferedReader(new FileReader(args[0]), 1 << 20)) {
            String line;
            while ((line = br.readLine()) != null) {
                if (line.isEmpty()) continue;
                int t1 = line.indexOf('\t');
                if (t1 < 0) continue;
                int t2 = line.indexOf('\t', t1 + 1);
                if (t2 < 0) continue;
                int t3 = line.indexOf('\t', t2 + 1);
                String vmaStr = line.substring(0, t1).trim();
                String name = (t3 < 0) ? line.substring(t2 + 1).trim() : line.substring(t2 + 1, t3).trim();
                if (name.isEmpty()) continue;

                long vma = Long.decode(vmaStr);
                Address addr = vmaToAddr(baseOff, vma);
                try {
                    Function f = funcMgr.getFunctionAt(addr);
                    if (f == null) {
                        funcMgr.createFunction(name, addr, new AddressSet(addr, addr), SourceType.USER_DEFINED);
                        fnLoaded++;
                    } else {
                        f.setName(name, SourceType.USER_DEFINED);
                        fnExisting++;
                    }
                } catch (Exception e) {
                    try {
                        String uniqueName = name + "_" + Long.toHexString(vma);
                        funcMgr.createFunction(uniqueName, addr, new AddressSet(addr, addr), SourceType.USER_DEFINED);
                        fnLoaded++;
                    } catch (Exception e2) {
                        try {
                            symTable.createLabel(addr, name, SourceType.USER_DEFINED);
                            fnLoaded++;
                        } catch (Exception e3) {
                            fnErrors++;
                        }
                    }
                }
                if ((fnLoaded + fnExisting) % 50000 == 0) {
                    println("  Loaded functions: " + (fnLoaded + fnExisting) + " (errors=" + fnErrors + ")");
                }
            }
        }
        println("Functions done: created=" + fnLoaded + ", renamed=" + fnExisting + ", errors=" + fnErrors);

        // 2. Load IL2CPP runtime helper symbols (and mark exception throwers NoReturn to prevent function bleed-through!)
        long[] helperVmas = new long[] {
            0x431741cL,
            0x43173c8L,
            0x4317508L,
            0x4317598L,
            0x431759cL,
            0x43176b4L,
            0x43176bcL,
            0x43176c4L,
            0x43176ccL,
            0x43176d4L,
            0x43176e0L,
            0x4317a44L,
        };
        String[] helperNames = new String[] {
            "il2cpp_codegen_initialize_runtime_metadata",
            "il2cpp_codegen_write_barrier",
            "il2cpp_codegen_new_array",
            "il2cpp_codegen_runtime_class_init",
            "il2cpp_codegen_is_inst",
            "il2cpp_codegen_object_new",
            "il2cpp_codegen_raise_exception",
            "il2cpp_codegen_raise_null_reference_exception",
            "il2cpp_codegen_raise_index_out_of_range_exception",
            "il2cpp_codegen_raise_divide_by_zero_exception",
            "il2cpp_codegen_raise_invalid_cast_exception",
            "il2cpp_codegen_raise_invalid_cast_detail",
        };
        boolean[] helperNoReturn = new boolean[] {
            false, false, false, false, false, false,
            true, true, true, true, true, true,
        };
        for (int i = 0; i < helperVmas.length; i++) {
            Address a = vmaToAddr(baseOff, helperVmas[i]);
            try {
                Function f = funcMgr.getFunctionAt(a);
                if (f == null) {
                    f = funcMgr.createFunction(helperNames[i], a, new AddressSet(a, a), SourceType.USER_DEFINED);
                } else {
                    f.setName(helperNames[i], SourceType.USER_DEFINED);
                }
                if (f != null && helperNoReturn[i]) {
                    f.setNoReturn(true);
                }
            } catch (Exception ignored) {}
        }
        println("Configured " + helperVmas.length + " IL2CPP runtime helpers (6 NoReturn throwers).");

        // 3. Load .data string literal labels
        int strLoaded = 0;
        try (BufferedReader br = new BufferedReader(new FileReader(args[1]), 1 << 20)) {
            String line;
            while ((line = br.readLine()) != null) {
                if (line.isEmpty()) continue;
                String[] parts = line.split("\t", 4);
                if (parts.length < 3) continue;
                long vma = Long.decode(parts[0].trim());
                String label = parts[2].trim();
                Address addr = vmaToAddr(baseOff, vma);
                try {
                    symTable.createLabel(addr, label, SourceType.USER_DEFINED);
                    strLoaded++;
                } catch (Exception ignored) {}
            }
        }
        println("String labels loaded: " + strLoaded);

        // 4. Optional GOT alias labels
        if (args.length >= 3 && args[2] != null && !args[2].isEmpty()) {
            int gotLoaded = 0;
            try (BufferedReader br = new BufferedReader(new FileReader(args[2]), 1 << 20)) {
                String line;
                while ((line = br.readLine()) != null) {
                    if (line.isEmpty()) continue;
                    String[] parts = line.split("\t", 3);
                    if (parts.length < 3) continue;
                    long gotVma = Long.decode(parts[0].trim());
                    String label = parts[2].trim();
                    Address addr = vmaToAddr(baseOff, gotVma);
                    try {
                        symTable.createLabel(addr, label, SourceType.USER_DEFINED);
                        gotLoaded++;
                    } catch (Exception ignored) {}
                }
            }
            println("GOT alias labels loaded: " + gotLoaded);
        }
    }
}
