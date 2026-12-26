using System;
using System.Collections.Generic;
using System.Text;
using Framework.Legacy.Core.Encoder;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Manager.Requests.Socket
{
    public abstract class TransactionSocketRequest : SocketRequest
    {
        private readonly string _productIdentifier;
        private readonly string _transactionIdentifier;

        protected TransactionSocketRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            _productIdentifier = param["item"];
            _transactionIdentifier = param["order"];
        }

        protected override void SendCompleted(IValue value)
        {
            IValue response = value["response"];
            IValue shopActionId = value["shop_action_id"];
            Dictionary<string, IValue> dict = new Dictionary<string, IValue>();
            dict["result"] = response;
            dict["product_identifier"] = new StringValue(_productIdentifier);
            dict["transaction_identifier"] = new StringValue(_transactionIdentifier);
            dict["shop_action_id"] = shopActionId;
            dict["status"] = new IntValue(1);
            _response = Encoding.UTF8.GetString(new JsonEncoder().Encode(new DictionaryValue(dict)));
            _isComplete = true;
            AnalyticsManager.TrackClientError("TransactionSocketRequest complete value = " + value.ToString(), "");
        }

        protected override void SendDataError(IValue value)
        {
            bool isComposite = value is CompositeValue;
            IValue response = isComposite ? value["response"] : value;
            string responseStr = response.AsString(null);
            IValue shopActionId = isComposite ? value["shop_action_id"] : new StringValue("none");
            Dictionary<string, IValue> dict = new Dictionary<string, IValue>();
            dict["result"] = response;
            dict["product_identifier"] = new StringValue(_productIdentifier);
            dict["transaction_identifier"] = new StringValue(_transactionIdentifier);
            dict["shop_action_id"] = shopActionId;
            int status = (responseStr == "match_found" || responseStr == "match_in_user" || responseStr == "wrong_product" || responseStr == "wrong_shop_action") ? 1 : 0;
            dict["status"] = new IntValue(status);
            _response = Encoding.UTF8.GetString(new JsonEncoder().Encode(new DictionaryValue(dict)));
            _isComplete = true;
            AnalyticsManager.TrackClientError("TransactionSocketRequest error value = " + value.ToString(), "");
        }
    }
}
