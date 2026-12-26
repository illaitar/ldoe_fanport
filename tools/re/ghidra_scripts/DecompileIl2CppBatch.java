// DecompileIl2CppBatch.java — Fast headless batch decompiler for targeted IL2CPP methods
// Args:
//   args[0]: path to target_methods.tsv (vma_hex \t len_hex \t class_name \t method_name \t signature)
//   args[1]: path to output JSONL file (one JSON object per decompiled method)
//   args[2]: per-method timeout seconds (optional, default 30)

import ghidra.app.cmd.disassemble.DisassembleCommand;
import ghidra.app.cmd.function.CreateFunctionCmd;
import ghidra.app.decompiler.DecompInterface;
import ghidra.app.decompiler.DecompileOptions;
import ghidra.app.decompiler.DecompileResults;
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.address.AddressSet;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.FunctionManager;
import ghidra.program.model.symbol.SourceType;

import java.io.BufferedReader;
import java.io.BufferedWriter;
import java.io.FileReader;
import java.io.FileWriter;

public class DecompileIl2CppBatch extends GhidraScript {

    private static String jsonEscape(String s) {
        if (s == null) return "null";
        StringBuilder sb = new StringBuilder(s.length() + 16);
        sb.append('"');
        for (int i = 0; i < s.length(); i++) {
            char c = s.charAt(i);
            switch (c) {
                case '"':  sb.append("\\\""); break;
                case '\\': sb.append("\\\\"); break;
                case '\b': sb.append("\\b"); break;
                case '\f': sb.append("\\f"); break;
                case '\n': sb.append("\\n"); break;
                case '\r': sb.append("\\r"); break;
                case '\t': sb.append("\\t"); break;
                default:
                    if (c < 0x20) {
                        sb.append(String.format("\\u%04x", (int) c));
                    } else {
                        sb.append(c);
                    }
            }
        }
        sb.append('"');
        return sb.toString();
    }

    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        if (args.length < 2) {
            throw new IllegalArgumentException("Usage: DecompileIl2CppBatch.java <target_methods.tsv> <out.jsonl> [timeout_sec]");
        }
        String manifestPath = args[0];
        String outPath = args[1];
        int timeoutSec = (args.length >= 3) ? Integer.parseInt(args[2]) : 30;

        long baseOff = currentProgram.getImageBase().getOffset();
        FunctionManager funcMgr = currentProgram.getFunctionManager();

        DecompInterface decomp = new DecompInterface();
        DecompileOptions opts = new DecompileOptions();
        decomp.setOptions(opts);
        decomp.toggleCCode(true);
        decomp.toggleSyntaxTree(false);
        decomp.setSimplificationStyle("decompile");
        if (!decomp.openProgram(currentProgram)) {
            throw new RuntimeException("Failed to open program in DecompInterface: " + decomp.getLastMessage());
        }

        int total = 0;
        int ok = 0;
        int failed = 0;

        try (BufferedReader br = new BufferedReader(new FileReader(manifestPath));
             BufferedWriter bw = new BufferedWriter(new FileWriter(outPath), 1 << 20)) {
            String line;
            while ((line = br.readLine()) != null) {
                if (line.isEmpty() || line.startsWith("#")) continue;
                String[] parts = line.split("\t", 5);
                if (parts.length < 4) continue;

                long vma = Long.decode(parts[0].trim());
                long len = Long.decode(parts[1].trim());
                String cls = parts[2].trim();
                String mname = parts[3].trim();
                String sig = (parts.length >= 5) ? parts[4].trim() : mname;
                total++;

                Address startAddr = currentProgram.getAddressFactory().getDefaultAddressSpace().getAddress(baseOff + vma);
                Address endAddr = (len > 0) ? startAddr.add(len - 1) : startAddr;

                // Disassemble strictly within the exact method byte range
                AddressSet rangeSet = new AddressSet(startAddr, endAddr);
                DisassembleCommand disCmd = new DisassembleCommand(startAddr, rangeSet, false);
                disCmd.applyTo(currentProgram, monitor);

                // Ensure function body matches the exact method range without spilling into neighbors
                Function func = funcMgr.getFunctionAt(startAddr);
                if (func != null) {
                    try {
                        func.setBody(rangeSet);
                    } catch (Exception ignored) {
                        // Trim overlapping neighbor function if any, then retry setBody
                        try {
                            funcMgr.removeFunction(startAddr);
                            func = funcMgr.createFunction(cls + "__" + mname, startAddr, rangeSet, SourceType.USER_DEFINED);
                        } catch (Exception ignored2) {
                            CreateFunctionCmd cf = new CreateFunctionCmd(cls + "__" + mname, startAddr, rangeSet, SourceType.USER_DEFINED);
                            cf.applyTo(currentProgram, monitor);
                            func = funcMgr.getFunctionAt(startAddr);
                        }
                    }
                } else {
                    try {
                        func = funcMgr.createFunction(cls + "__" + mname, startAddr, rangeSet, SourceType.USER_DEFINED);
                    } catch (Exception ignored) {
                        CreateFunctionCmd cf = new CreateFunctionCmd(cls + "__" + mname, startAddr, rangeSet, SourceType.USER_DEFINED);
                        cf.applyTo(currentProgram, monitor);
                        func = funcMgr.getFunctionAt(startAddr);
                    }
                }

                String cCode = "";
                String err = "";
                if (func == null) {
                    err = "Function creation failed at 0x" + Long.toHexString(vma);
                    failed++;
                } else {
                    DecompileResults res = decomp.decompileFunction(func, timeoutSec, monitor);
                    if (res != null && res.decompileCompleted() && res.getDecompiledFunction() != null) {
                        cCode = res.getDecompiledFunction().getC();
                        ok++;
                    } else {
                        err = (res != null) ? res.getErrorMessage() : "null DecompileResults";
                        failed++;
                    }
                }

                bw.write("{\"vma\":\"0x" + Long.toHexString(vma) + "\",\"len\":\"0x" + Long.toHexString(len)
                    + "\",\"class\":" + jsonEscape(cls)
                    + ",\"method\":" + jsonEscape(mname)
                    + ",\"signature\":" + jsonEscape(sig)
                    + ",\"error\":" + jsonEscape(err)
                    + ",\"code\":" + jsonEscape(cCode) + "}\n");

                if (total % 25 == 0) {
                    println("Decompiled " + total + " methods (ok=" + ok + ", failed=" + failed + ")");
                }
            }
        } finally {
            decomp.dispose();
        }
        println("Batch complete: total=" + total + ", ok=" + ok + ", failed=" + failed);
    }
}
