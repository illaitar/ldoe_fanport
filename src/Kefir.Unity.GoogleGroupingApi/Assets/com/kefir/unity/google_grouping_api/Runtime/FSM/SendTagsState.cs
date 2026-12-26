// PORTED_CLASS: Assets.com.kefir.unity.google_grouping_api.Runtime.FSM.SendTagsState
using System.Net;

namespace Assets.com.kefir.unity.google_grouping_api.Runtime.FSM
{
    internal class SendTagsState : State
    {
        // PORTED_RVA: 0x8c54b78
        public override string Id => "SendTagsState";

        // PORTED_RVA: 0x8c54bb8
        public SendTagsState(StateMachine stateMachine, Model model)
            : base(stateMachine, model)
        {
        }

        // PORTED_RVA: 0x8c54bbc
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x8c54bc0
        protected override void OnStop()
        {
        }

        // PORTED_RVA: 0x8c54bc4
        protected override void OnUpdate()
        {
            if (_model.TagsCollection.Count == 0)
            {
                return;
            }

            TagItem item = _model.TagsCollection.Peek();
            if (item.State == TagState.Ready)
            {
                item.State = TagState.InProcess;
                _model.SendTag(item);
            }
            else if (item.State == TagState.Success)
            {
                _model.TagsCollection.Dequeue();
            }
            else if (item.State == TagState.Failed)
            {
                item.State = TagState.Ready;
                if (item.ResponseStatusCode == HttpStatusCode.NotFound)
                {
                    _stateMachine.Model.ClearToken();
                    _stateMachine.TriggerState(_stateMachine.StatesFactory.CreateRequestAccessGrantState());
                }
                else
                {
                    _stateMachine.TriggerState(_stateMachine.StatesFactory.CreateScheduleRetrySendTagState());
                }
            }
        }
    }
}
