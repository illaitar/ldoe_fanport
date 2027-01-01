using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Manager;
using Assets.Core.Models.Builder;
using Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Ldoe.Tests.Harness;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.TestTools;

namespace Ldoe.Tests.Regressions
{
    public class BuilderModeTests
    {
        [UnityTest]
        public IEnumerator RoofAutoHide_AndBuilderOperations_KeepChestsVisibleAndInputBalanced()
        {
            yield return LdoeTestSession.EnsureBooted("home", 0);
            yield return LdoeTestSession.ResetForTest();

            using (LogScope logs = new LogScope())
            {
                yield return LdoeTestSession.EnterLocation("Base_01", 0, fresh: true);

                GameManager gm = LdoeTestSession.GM;
                BattleController bc = LdoeTestSession.CurrentBattle;
                Assert.IsNotNull(bc, "BattleController missing on Base_01");

                int rx = 10, rz = 10;
                List<(int, int)> wallCoords = null;
                yield return PlayerActionsHelper.BuildTestRoom(gm, bc, (x, z, walls) =>
                {
                    rx = x;
                    rz = z;
                    wallCoords = walls;
                });

                BuilderController bCtrl = bc.BuilderController;
                var fGrid = bCtrl.BuilderGridFurniture;
                var wGrid = bCtrl.BuilderGridWall;
                var fnGrid = bCtrl.BuilderGridFoundation;
                var fDict = fGrid.Grid;
                var wDict = wGrid.Grid;
                var fnDict = fnGrid.Grid;

                // 1) Roof auto-hide inside 4-walled room and restore outside
                IDictionary roofDict = ReflectionInspect.Get(bCtrl, "_roof") as IDictionary;
                Assert.IsTrue(roofDict != null && roofDict.Contains((rx * 2 + 1, rz * 2 + 1)), "Room roof tile missing");
                Assert.IsFalse(bCtrl.IsRootShow, "Home roof should start hidden");
                Assert.IsFalse(bCtrl.IsRoofVisuallyEnabled, "Home roof should start visually off");

                CharacterModel pChar = bc.Character;
                Vector3 origPos = pChar.Position;
                Transform playerTransform = bc.Characters.TryGetValue(pChar, out var pCtrl)
                    ? ReflectionInspect.Get(pCtrl, "CachedTransform") as Transform
                    : null;

                void MovePlayer(Vector3 pos)
                {
                    if (playerTransform != null) playerTransform.position = pos;
                    pChar.SetPosition(pos, true, false, true);
                }

                bool IsChestRendererEnabled((int, int) key)
                {
                    if (!fDict.TryGetValue(key, out var ctrl)) return false;
                    object cont = ReflectionInspect.Get(ctrl, "Container");
                    IList rends = ReflectionInspect.Get(cont, "Renderers") as IList;
                    return rends != null && rends.Count > 0 && rends[0] is Renderer r && r.enabled;
                }

                Vector3 insidePos = fGrid.GetGridCellPosition(new BuilderCellCoords(rx, rz));
                Vector3 outsidePos = fGrid.GetGridCellPosition(new BuilderCellCoords(Math.Max(1, rx - 2), Math.Max(1, rz - 2)));

                MovePlayer(outsidePos);
                yield return null;
                ReflectionInspect.Call(bCtrl, "ShowRoof", true);
                yield return null;
                yield return null;
                Assert.IsTrue(bCtrl.IsRoofVisuallyEnabled, "Roof should be visible when player is outside");
                Assert.IsFalse(IsChestRendererEnabled((rx, rz)), "Chest inside closed room should hide under roof");

                MovePlayer(insidePos);
                yield return null;
                yield return null;
                Assert.IsTrue((bool)ReflectionInspect.Call(bCtrl, "IsPositionUnderRoof", insidePos), "Inside room position not detected under roof");
                Assert.IsFalse(bCtrl.IsRoofVisuallyEnabled, "Roof should auto-hide when player enters room");
                Assert.IsTrue(IsChestRendererEnabled((rx, rz)), "Chest should become visible when player enters room");

                MovePlayer(outsidePos);
                yield return null;
                yield return null;
                Assert.IsTrue(bCtrl.IsRoofVisuallyEnabled, "Roof should restore when player exits room");

                ReflectionInspect.Call(bCtrl, "ShowRoof", false);
                yield return null;
                Assert.IsFalse(bCtrl.IsRoofVisuallyEnabled);
                Assert.IsTrue(IsChestRendererEnabled((rx, rz)));
                MovePlayer(origPos);

                // 2) Builder enter/rotate/move/upgrade/exit + input stack balance
                object bUiCont = ReflectionInspect.Get(bc.BattleUiController, "Container");
                object builderUi = ReflectionInspect.Get(bUiCont, "BuilderUiController");
                object builderUiCont = ReflectionInspect.Get(builderUi, "Container");
                Button closeBtn = ReflectionInspect.Get(builderUiCont, "CloseButton") as Button;
                GameObject rootGo = ReflectionInspect.Get(builderUiCont, "RootGo") as GameObject;
                IList tabCtrls = ReflectionInspect.Get(builderUi, "_tabControllers") as IList;

                var inputSm = gm.InputController.InputModel.StateMachine;
                int smStackBefore = (ReflectionInspect.Get(inputSm, "_statesStack") as ICollection)?.Count ?? -1;

                bc.BattleUiModelView.UiSelection.Item = UiState.Builder;
                bCtrl.ChangeBuilderMode(true);
                yield return new WaitForSecondsRealtime(0.15f);

                Assert.IsTrue(bCtrl.BuilderMode, "Failed to enter BuilderMode");
                Assert.IsTrue(closeBtn != null && closeBtn.gameObject.activeInHierarchy && closeBtn.interactable, "CloseButton not ready");
                Assert.Greater(PlayerActionsHelper.CountTransparentOrInvisibleChests(fDict, out _), 0, "Expected chests to dim on Tab 0");

                // Switch to Tab 1 (Furniture), rotate chest without draft
                (ReflectionInspect.Get(ReflectionInspect.Get(tabCtrls[1], "Container"), "Button") as Button)?.onClick.Invoke();
                yield return null;

                BuilderCellCoords chestCoords = new BuilderCellCoords(rx, rz);
                ReflectionInspect.SetField(bCtrl, "_selectCoords", chestCoords);
                ReflectionInspect.Call(bCtrl, "SelectStructure", chestCoords, fGrid);
                yield return null;

                var chestCtrl = fDict[(rx, rz)];
                int rotBefore = (int)ReflectionInspect.Get(ReflectionInspect.Get(chestCtrl, "Container"), "RotationIndex");
                bCtrl.RotateBuilding();
                yield return null;
                int rotAfter = (int)ReflectionInspect.Get(ReflectionInspect.Get(chestCtrl, "Container"), "RotationIndex");
                Assert.AreNotEqual(rotBefore, rotAfter, "RotateBuilding without draft failed");

                // Move + rotate chest and verify it remains visible after CompleteMoving
                bCtrl.PrepareMoving();
                yield return null;
                bCtrl.RotateBuilding();
                ReflectionInspect.Call(bCtrl, "MoveDraft", new BuilderCellCoords(rx, rz + 1));
                yield return null;
                bCtrl.CompleteMoving();
                yield return null;
                Assert.IsTrue(fDict.ContainsKey((rx, rz + 1)), "Moved chest missing from destination cell");
                GameObject movedGo = ReflectionInspect.Get(ReflectionInspect.Get(fDict[(rx, rz + 1)], "Container"), "GameObject") as GameObject;
                Assert.IsTrue(movedGo != null && movedGo.activeSelf, "Moved chest invisible after CompleteMoving");

                // Back to Tab 0, upgrade floor + wall
                (ReflectionInspect.Get(ReflectionInspect.Get(tabCtrls[0], "Container"), "Button") as Button)?.onClick.Invoke();
                yield return null;

                var floorBefore = fnDict[(rx, rz)];
                ((IGradableBuilding)ReflectionInspect.Get(floorBefore, "Building")).SetGrade(1);
                bCtrl.UpgradeBuilding(floorBefore);
                yield return null;
                Assert.IsTrue(fnDict.ContainsKey((rx, rz)) && !ReferenceEquals(fnDict[(rx, rz)], floorBefore), "Floor upgrade failed");

                (int, int) firstWall = wallCoords[0];
                var wallBefore = wDict[firstWall];
                ((IGradableBuilding)ReflectionInspect.Get(wallBefore, "Building")).SetGrade(1);
                bCtrl.UpgradeBuilding(wallBefore);
                yield return null;
                Assert.IsTrue(wDict.ContainsKey(firstWall) && !ReferenceEquals(wDict[firstWall], wallBefore), "Wall upgrade failed");

                // Exit via CloseButton and verify zero dimmed chests & balanced input stack
                closeBtn.onClick.Invoke();
                yield return new WaitForSecondsRealtime(0.25f);

                Assert.IsFalse(bCtrl.BuilderMode, "BuilderMode stayed true after CloseButton");
                Assert.IsFalse(rootGo.activeSelf, "Builder rootGo stayed active after exit");
                Assert.AreEqual(UiState.Main, bc.BattleUiModelView.UiSelection.Item, "UiSelection did not return to Main");
                Assert.IsFalse(bCtrl.HasDraft, "Draft leaked after exit");
                int smStackAfter1 = (ReflectionInspect.Get(inputSm, "_statesStack") as ICollection)?.Count ?? -1;
                Assert.AreEqual(smStackBefore, smStackAfter1, "InputStateMachine stack unbalanced after Builder exit");

                int badChests = PlayerActionsHelper.CountTransparentOrInvisibleChests(fDict, out string chestDiag);
                Assert.AreEqual(0, badChests, "Transparent/invisible chests remained after exit: " + chestDiag);

                // Verify RuntimeFileLogger recorded [BUILDER] diagnostics
                RuntimeFileLogger.Flush();
                string logPath = RuntimeFileLogger.LogFilePath;
                if (!string.IsNullOrEmpty(logPath) && File.Exists(logPath))
                {
                    using (var fs = new FileStream(logPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var sr = new StreamReader(fs))
                    {
                        Assert.IsTrue(sr.ReadToEnd().Contains("[BUILDER]"), "Missing [BUILDER] entries in RuntimeFileLogger");
                    }
                }

                logs.AssertClean("BuilderModeAndRoof");
            }
        }

        [UnityTest]
        public IEnumerator BuilderMode_StressCycles_InventoryTransition_ConfirmCancel_AndChestReplace()
        {
            yield return LdoeTestSession.EnsureBooted("home", 0);
            yield return LdoeTestSession.ResetForTest();

            using (LogScope logs = new LogScope())
            {
                yield return LdoeTestSession.EnterLocation("Base_01", 0, fresh: true);

                GameManager gm = LdoeTestSession.GM;
                BattleController bc = LdoeTestSession.CurrentBattle;
                BuilderController bCtrl = bc.BuilderController;
                BuilderModel bModel = (BuilderModel)bCtrl.LocationModel.BuilderModel;
                var fGrid = bCtrl.BuilderGridFurniture;
                var fDict = fGrid.Grid;

                int rx = 10, rz = 10;
                yield return PlayerActionsHelper.BuildTestRoom(gm, bc, (x, z, _) => { rx = x; rz = z; });

                object bUiCont = ReflectionInspect.Get(bc.BattleUiController, "Container");
                object builderUi = ReflectionInspect.Get(bUiCont, "BuilderUiController");
                object builderUiCont = ReflectionInspect.Get(builderUi, "Container");
                Button closeBtn = ReflectionInspect.Get(builderUiCont, "CloseButton") as Button;
                GameObject rootGo = ReflectionInspect.Get(builderUiCont, "RootGo") as GameObject;
                IList tabCtrls = ReflectionInspect.Get(builderUi, "_tabControllers") as IList;
                object buildBtnsCtrl = ReflectionInspect.Get(bUiCont, "BuildButtonsController");
                IList buildButtons = ReflectionInspect.Get(ReflectionInspect.Get(buildBtnsCtrl, "Container"), "Buttons") as IList;

                Button FindBuildBtn(string typeName)
                {
                    if (buildButtons == null) return null;
                    foreach (object b in buildButtons)
                    {
                        if (b.GetType().Name == typeName)
                        {
                            return ReflectionInspect.Get(ReflectionInspect.Get(b, "Container"), "Button") as Button;
                        }
                    }
                    return null;
                }

                // Scenario 1: Open Inventory ("stats") -> HideDialog -> Enter Builder -> Close
                bc.DialogsController.ShowDialogAsync("stats", null);
                yield return new WaitForSecondsRealtime(0.5f);
                bc.DialogsController.HideDialog();
                bc.BattleUiModelView.UiSelection.Item = UiState.Builder;
                bCtrl.ChangeBuilderMode(true);
                yield return new WaitForSecondsRealtime(0.4f);
                Assert.IsTrue(bCtrl.BuilderMode, "Scenario 1: failed to enter Builder after Inventory");
                closeBtn.onClick.Invoke();
                yield return new WaitForSecondsRealtime(0.35f);
                Assert.IsFalse(bCtrl.BuilderMode, "Scenario 1: failed to exit Builder");
                Assert.AreEqual(0, PlayerActionsHelper.CountTransparentOrInvisibleChests(fDict, out string d1), "Scenario 1 bad chests: " + d1);

                // Scenario 2: Select chest -> Destroy -> Cancel ConfirmDeleteDialog -> Close
                bc.BattleUiModelView.UiSelection.Item = UiState.Builder;
                bCtrl.ChangeBuilderMode(true);
                yield return new WaitForSecondsRealtime(0.2f);
                (ReflectionInspect.Get(ReflectionInspect.Get(tabCtrls[1], "Container"), "Button") as Button)?.onClick.Invoke();
                yield return null;
                BuilderCellCoords c0 = new BuilderCellCoords(rx, rz);
                ReflectionInspect.SetField(bCtrl, "_selectCoords", c0);
                ReflectionInspect.Call(bCtrl, "SelectStructure", c0, fGrid);
                yield return null;
                FindBuildBtn("DestroyBuildButton")?.onClick.Invoke();
                yield return new WaitForSecondsRealtime(0.5f);
                ConfirmDeleteDialog cd = UnityEngine.Object.FindFirstObjectByType<ConfirmDeleteDialog>();
                if (cd != null)
                {
                    (ReflectionInspect.Get(cd, "CancelButton") as Button)?.onClick.Invoke();
                }
                yield return new WaitForSecondsRealtime(0.5f);
                closeBtn.onClick.Invoke();
                yield return new WaitForSecondsRealtime(0.3f);
                Assert.IsFalse(bCtrl.BuilderMode, "Scenario 2: CloseButton broken after ConfirmDeleteDialog cancel");

                // Scenario 3: Rapid cycles with selection, PrepareMoving, StartBuilding draft, and close without deselect
                for (int cyc = 1; cyc <= 6; cyc++)
                {
                    bc.BattleUiModelView.UiSelection.Item = UiState.Builder;
                    bCtrl.ChangeBuilderMode(true);
                    yield return new WaitForSecondsRealtime(0.12f);

                    if (cyc == 3)
                    {
                        (ReflectionInspect.Get(ReflectionInspect.Get(tabCtrls[1], "Container"), "Button") as Button)?.onClick.Invoke();
                        yield return null;
                        ReflectionInspect.SetField(bCtrl, "_selectCoords", c0);
                        ReflectionInspect.Call(bCtrl, "SelectStructure", c0, fGrid);
                        yield return null;
                    }
                    else if (cyc == 4)
                    {
                        (ReflectionInspect.Get(ReflectionInspect.Get(tabCtrls[1], "Container"), "Button") as Button)?.onClick.Invoke();
                        yield return null;
                        ReflectionInspect.SetField(bCtrl, "_selectCoords", c0);
                        ReflectionInspect.Call(bCtrl, "SelectStructure", c0, fGrid);
                        yield return null;
                        bCtrl.PrepareMoving();
                        yield return null;
                    }
                    else if (cyc == 5)
                    {
                        (ReflectionInspect.Get(ReflectionInspect.Get(tabCtrls[1], "Container"), "Button") as Button)?.onClick.Invoke();
                        yield return null;
                        var chestView = gm.References.FurnitureViews["furniture_chest_4"];
                        bCtrl.StartBuilding(chestView, true);
                        yield return new WaitForSecondsRealtime(0.1f);
                    }

                    closeBtn.onClick.Invoke();
                    yield return new WaitForSecondsRealtime(0.2f);
                    Assert.IsFalse(bCtrl.BuilderMode || rootGo.activeSelf, $"Scenario 3 cycle {cyc}: failed to close Builder");
                    Assert.AreEqual(0, PlayerActionsHelper.CountTransparentOrInvisibleChests(fDict, out string dc), $"Scenario 3 cycle {cyc} bad chests: " + dc);
                }

                // Scenario 4: Chest upgrade via ReplaceClientFurniture while on Tab 0
                if (gm.References.BuilderFurnitures.TryGetValue("furniture_chest_3", out var c3Desc))
                {
                    bc.BattleUiModelView.UiSelection.Item = UiState.Builder;
                    bCtrl.ChangeBuilderMode(true);
                    yield return new WaitForSecondsRealtime(0.15f);
                    var chestModel = (IFurnitureBuilding)ReflectionInspect.Get(fDict[(rx, rz)], "Building");
                    ReflectionInspect.Call(bModel, "ReplaceClientFurniture", chestModel, c3Desc, gm.Player);
                    yield return new WaitForSecondsRealtime(0.2f);
                    (ReflectionInspect.Get(ReflectionInspect.Get(tabCtrls[1], "Container"), "Button") as Button)?.onClick.Invoke();
                    yield return null;
                    (ReflectionInspect.Get(ReflectionInspect.Get(tabCtrls[0], "Container"), "Button") as Button)?.onClick.Invoke();
                    yield return null;
                    closeBtn.onClick.Invoke();
                    yield return new WaitForSecondsRealtime(0.25f);
                    Assert.AreEqual(0, PlayerActionsHelper.CountTransparentOrInvisibleChests(fDict, out string d4), "Scenario 4 upgraded chest stayed transparent: " + d4);
                }

                logs.AssertClean("BuilderModeStress");
            }
        }
    }
}
