// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.Core.ActsAndBunkersModel
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.Descriptions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;
using LdoeClient.Utils;

namespace Assets.Core.Game.Dialogs.ActsDialog.Core
{
    public class ActsAndBunkersModel : IModel, ISerializableObject
    {
        private readonly EntityContext _context;

        // PORTED_RVA: 0x52e7520
        public bool IsSerializable => true;

        // PORTED_RVA: 0x52e7528
        public ActsPanelModel ActModel { get; }

        // PORTED_RVA: 0x52e7530
        public BunkersModel BunkersModel { get; }

        // PORTED_RVA: 0x52e7538
        // PORTED_RVA: 0x52e7540
        public Selection<IPanelModel> SelectionPanel { get; set; }

        // PORTED_RVA: 0x52e7548
        public ActsAndBunkersModel(EntityContext context, IDictionary<string, object> initNode)
        {
            SelectionPanel = new Selection<IPanelModel>();
            _context = context;
            ActModel = new ActsPanelModel(_context, _context.References.ActsAndBunkersDialogDescription.ActsDescription, initNode.TryGetNode("acts"));
            BunkersDescription bunkersDescription = _context.References.ActsAndBunkersDialogDescription.BunkersDescription;
            if (bunkersDescription.AvailableBunkersDialogRequirement.Check(_context.Player, _context.Arguments))
            {
                BunkersModel = new BunkersModel(_context, bunkersDescription, initNode.TryGetNode("bunkers"));
                BunkersModel.LevelUp += OnBunkerLevelUp;
                BunkersModel.ChestTimeFinished += OnBunkerChestTimeFinished;
            }
            else
            {
                BunkersModel = new BunkersModel();
            }
        }

        // PORTED_RVA: 0x52e80a8
        private void OnBunkerLevelUp()
        {
            if (SelectionPanel.Item?.Id != "bunkers")
            {
                BunkersModel.SetCountNotify(BunkersModel.GetCountNotify() + 1);
            }
        }

        // PORTED_RVA: 0x52e8210
        private void OnBunkerChestTimeFinished()
        {
            if (SelectionPanel.Item?.Id != "bunkers")
            {
                BunkersModel.SetCountNotify(BunkersModel.GetCountNotify() + 1);
            }
        }

        // PORTED_RVA: 0x52e8350
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("bunkers", BunkersModel);
            writer.WriteDictionaryEnd();
        }
    }
}
