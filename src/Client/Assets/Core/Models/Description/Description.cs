// PORTED_CLASS: Assets.Core.Models.Description.Description
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Models.Description
{
    public abstract class Description : IDescription, IIdentified
    {
        // PORTED_RVA: 0x5e1fa7c
        // PORTED_RVA: 0x5e1fa84
        public string Id { get; protected set; }

        // PORTED_RVA: 0x5e1ee10
        protected Description(string id, IDictionary<string, object> descrNode)
        {
            Id = id;
        }

        // PORTED_RVA: 0x6608568
        public static T BuildTypedDescription<T>(IDictionary<string, object> node)
        {
            return FactoryManager.Factory.Build<T>(node.GetString("type", ""), node);
        }

        // PORTED_RVA: 0x6608a18
        public static TOut BuildTypedDescription<T, TOut>(IDictionary<string, object> node) where TOut : T
        {
            return (TOut)(object)FactoryManager.Factory.Build<T>(node.GetString("type", ""), node);
        }

        // PORTED_RVA: 0x6608c64
        public static T BuildTypedDescription<T>(string id, IDictionary<string, object> node)
        {
            return FactoryManager.Factory.Build<T>(node.GetString("type", ""), id, node);
        }

        // PORTED_RVA: 0x6609008
        public static TOut BuildTypedDescription<T, TOut>(string id, IDictionary<string, object> node) where TOut : T
        {
            return (TOut)(object)FactoryManager.Factory.Build<T>(node.GetString("type", ""), id, node);
        }

        // PORTED_RVA: 0x660edfc
        public static Descriptions<T> CreateTypedDescriptions<T>(IDictionary<string, object> descrNode) where T : IDescription
        {
            Descriptions<T> descriptions = new Descriptions<T>(descrNode.Count);
            foreach (string key in descrNode.Keys)
            {
                IDictionary<string, object> node = descrNode.GetNode(key);
                descriptions.Add(key, FactoryManager.Factory.Build<T>(node.GetString("type", ""), key, node));
            }
            return descriptions;
        }

        // PORTED_RVA: 0x660c714
        public static Descriptions<T> CreateDescriptions<T>(IDictionary<string, object> descrNode) where T : IDescription
        {
            Descriptions<T> descriptions = new Descriptions<T>(descrNode.Count);
            foreach (string key in descrNode.Keys)
            {
                IDictionary<string, object> node = descrNode.GetNode(key);
                descriptions.Add(key, FactoryManager.Factory.SimpleBuild<T>(key, node));
            }
            return descriptions;
        }

        // PORTED_RVA: 0x660a83c
        public static T CreateDescription<T>(string id, IDictionary<string, object> descrNode) where T : IDescription
        {
            return FactoryManager.Factory.SimpleBuild<T>(id, descrNode);
        }

        // PORTED_RVA: 0x660ab48
        public static IList<T> CreateDescriptionList<T>(IList<IDictionary<string, object>> nodeList) where T : IDescription
        {
            IList<T> list = new List<T>(nodeList.Count);
            foreach (IDictionary<string, object> node in nodeList)
            {
                list.Add(FactoryManager.Factory.SimpleBuild<T>(node.GetString("id", ""), node));
            }
            return list;
        }

        // PORTED_RVA: 0x660be34
        public static IList<T> CreateDescriptionList<T>(IList<IDictionary<string, object>> nodeList, Func<IDictionary<string, object>, T> builder) where T : IDescription
        {
            IList<T> list = new List<T>(nodeList.Count);
            foreach (IDictionary<string, object> node in nodeList)
            {
                list.Add(builder(node));
            }
            return list;
        }

        // PORTED_RVA: 0x660d2b8
        public static Descriptions<T> CreateDescriptions<T>(IDictionary<string, object> descrNode, Func<string, IDictionary<string, object>, T> builder) where T : IDescription
        {
            Descriptions<T> descriptions = new Descriptions<T>(descrNode.Count);
            foreach (string key in descrNode.Keys)
            {
                IDictionary<string, object> node = descrNode.GetNode(key);
                descriptions.Add(key, builder(key, node));
            }
            return descriptions;
        }

        // PORTED_RVA: 0x660b724
        public static IList<TOut> CreateDescriptionList<T, TOut>(IList<IDictionary<string, object>> nodeList) where T : IDescription where TOut : T
        {
            IList<TOut> list = new List<TOut>(nodeList.Count);
            foreach (IDictionary<string, object> node in nodeList)
            {
                list.Add((TOut)(object)FactoryManager.Factory.SimpleBuild<T>(node.GetString("id", ""), node));
            }
            return list;
        }

        // PORTED_RVA: 0x660e4ac
        public static IList<T> CreateTypedDescriptionListWithId<T>(IList<IDictionary<string, object>> nodeList) where T : IDescription
        {
            IList<T> list = new List<T>(nodeList.Count);
            foreach (IDictionary<string, object> node in nodeList)
            {
                list.Add(BuildTypedDescription<T>(node.GetString("id", ""), node));
            }
            return list;
        }

        // PORTED_RVA: 0x660dbf4
        public static IList<T> CreateTypedDescriptionList<T>(IList<IDictionary<string, object>> nodeList)
        {
            IList<T> list = new List<T>(nodeList.Count);
            foreach (IDictionary<string, object> node in nodeList)
            {
                list.Add(BuildTypedDescription<T>(node));
            }
            return list;
        }

        // PORTED_RVA: 0x66086a0
        public static T BuildTypedDescription<T>(params object[] param)
        {
            return FactoryManager.Factory.Build<T>(param);
        }

        // PORTED_RVA: 0x6606b30
        public static Dictionary<string, T> BuildDictionaryDescription<T>(IDictionary<string, object> initNode) where T : IDescription
        {
            Dictionary<string, T> dict = new Dictionary<string, T>(initNode.Count);
            foreach (string key in initNode.Keys)
            {
                IDictionary<string, object> node = initNode.GetNode(key);
                dict.Add(key, FactoryManager.Factory.SimpleBuild<T>(key, node));
            }
            return dict;
        }

        // PORTED_RVA: 0x6607724
        public static Dictionary<string, TOut> BuildDictionaryDescription<T, TOut>(IDictionary<string, object> initNode) where T : IDescription where TOut : T
        {
            Dictionary<string, TOut> dict = new Dictionary<string, TOut>(initNode.Count);
            foreach (string key in initNode.Keys)
            {
                IDictionary<string, object> node = initNode.GetNode(key);
                dict.Add(key, (TOut)(object)FactoryManager.Factory.SimpleBuild<T>(key, node));
            }
            return dict;
        }

        // PORTED_RVA: 0x6607e48
        public static Dictionary<string, TResult> BuildInjectedDictionaryDescription<TResult, TInjected>(IDictionary<string, object> initNode) where TResult : IDescription where TInjected : TResult
        {
            Dictionary<string, TResult> dict = new Dictionary<string, TResult>(initNode.Count);
            foreach (string key in initNode.Keys)
            {
                IDictionary<string, object> node = initNode.GetNode(key);
                dict.Add(key, (TResult)(object)FactoryManager.Factory.SimpleBuild<TInjected>(key, node));
            }
            return dict;
        }

        // PORTED_RVA: 0x6609454
        public static Dictionary<string, T> BuildTypedDictionaryDescription<T>(IDictionary<string, object> initNode) where T : ITypedDescription
        {
            Dictionary<string, T> dict = new Dictionary<string, T>(initNode.Count);
            foreach (string key in initNode.Keys)
            {
                IDictionary<string, object> node = initNode.GetNode(key);
                dict.Add(key, FactoryManager.Factory.Build<T>(node.GetString("type", ""), key, node));
            }
            return dict;
        }

        // PORTED_RVA: 0x660a0d4
        public static Dictionary<string, TOut> BuildTypedDictionaryDescription<T, TOut>(IDictionary<string, object> initNode) where T : ITypedDescription where TOut : T
        {
            Dictionary<string, TOut> dict = new Dictionary<string, TOut>(initNode.Count);
            foreach (string key in initNode.Keys)
            {
                IDictionary<string, object> node = initNode.GetNode(key);
                dict.Add(key, (TOut)(object)FactoryManager.Factory.Build<T>(node.GetString("type", ""), key, node));
            }
            return dict;
        }
    }
}
