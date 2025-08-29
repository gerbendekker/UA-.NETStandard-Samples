using System;
using System.Collections.Generic;
using Opc.Ua;

namespace Quickstarts.SimpleEvents
{
    public class SimaticAlarmConditionState : AlarmConditionState
    {
        #region Fields
        private PropertyState<LocalizedText> _additionalText01;
        private PropertyState<LocalizedText> _additionalText02;
        private PropertyState<LocalizedText> _additionalText03;
        private PropertyState<LocalizedText> _additionalText04;
        private PropertyState<LocalizedText> _additionalText05;
        private PropertyState<LocalizedText> _additionalText06;
        private PropertyState<LocalizedText> _additionalText07;
        private PropertyState<LocalizedText> _additionalText08;
        private PropertyState<LocalizedText> _additionalText09;

        //private PropertyState<SimaticAssociatedAlarmValue> _associatedValue01;
        //private PropertyState<SimaticAssociatedAlarmValue> _associatedValue02;
        //private PropertyState<SimaticAssociatedAlarmValue> _associatedValue03;
        //private PropertyState<SimaticAssociatedAlarmValue> _associatedValue04;
        //private PropertyState<SimaticAssociatedAlarmValue> _associatedValue05;
        //private PropertyState<SimaticAssociatedAlarmValue> _associatedValue06;
        //private PropertyState<SimaticAssociatedAlarmValue> _associatedValue07;
        //private PropertyState<SimaticAssociatedAlarmValue> _associatedValue08;
        //private PropertyState<SimaticAssociatedAlarmValue> _associatedValue09;
        //private PropertyState<SimaticAssociatedAlarmValue> _associatedValue10;

        private PropertyState<LocalizedText> _infoText;
        private PropertyState<ushort> _id;
        private PropertyState<ushort> _displayClass;
        private PropertyState<ushort> _groupId;
        private PropertyState<int> _producerId;
        #endregion

        /// <summary>
        /// Initializes the type with its default attribute values.
        /// </summary>
        public SimaticAlarmConditionState(NodeState parent) : base(parent)
        {
        }

        /// <summary>
        /// Returns the id of the default type definition node for the instance.
        /// </summary>
        protected override NodeId GetDefaultTypeDefinitionId(NamespaceTable namespaceUris)
        {
            return Opc.Ua.NodeId.Create(ObjectTypes.SimaticAlarmConditionType, Namespaces.SiemensEvents, namespaceUris);
        }

        #region Public Properties

        /// <remarks />
        public PropertyState<LocalizedText> AdditionalText01
        {
            get
            {
                return _additionalText01;
            }

            set
            {
                if (!Object.ReferenceEquals(_additionalText01, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                _additionalText01 = value;
            }
        }

        public PropertyState<LocalizedText> AdditionalText02
        {
            get
            {
                return _additionalText02;
            }

            set
            {
                if (!Object.ReferenceEquals(_additionalText02, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                _additionalText02 = value;
            }
        }

        public PropertyState<LocalizedText> AdditionalText03
        {
            get
            {
                return _additionalText03;
            }
            set
            {
                if (!Object.ReferenceEquals(_additionalText03, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }
                _additionalText03 = value;
            }
        }
        public PropertyState<LocalizedText> AdditionalText04
        {
            get
            {
                return _additionalText04;
            }
            set
            {
                if (!Object.ReferenceEquals(_additionalText04, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }
                _additionalText04 = value;
            }
        }
        public PropertyState<LocalizedText> AdditionalText05
        {
            get
            {
                return _additionalText05;
            }
            set
            {
                if (!Object.ReferenceEquals(_additionalText05, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }
                _additionalText05 = value;
            }
        }
        public PropertyState<LocalizedText> AdditionalText06
        {
            get
            {
                return _additionalText06;
            }
            set
            {
                if (!Object.ReferenceEquals(_additionalText06, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }
                _additionalText06 = value;
            }
        }
        public PropertyState<LocalizedText> AdditionalText07
        {
            get
            {
                return _additionalText07;
            }
            set
            {
                if (!Object.ReferenceEquals(_additionalText07, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }
                _additionalText07 = value;
            }
        }
        public PropertyState<LocalizedText> AdditionalText08
        {
            get
            {
                return _additionalText08;
            }
            set
            {
                if (!Object.ReferenceEquals(_additionalText08, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }
                _additionalText08 = value;
            }
        }
        public PropertyState<LocalizedText> AdditionalText09
        {
            get
            {
                return _additionalText09;
            }
            set
            {
                if (!Object.ReferenceEquals(_additionalText09, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }
                _additionalText09 = value;
            }
        }

        public string AssociatedValue01 { get; set; }
        public string AssociatedValue02 { get; set; }
        public string AssociatedValue03 { get; set; }
        public string AssociatedValue04 { get; set; }
        public string AssociatedValue05 { get; set; }
        public string AssociatedValue06 { get; set; }
        public string AssociatedValue07 { get; set; }
        public string AssociatedValue08 { get; set; }
        public string AssociatedValue09 { get; set; }
        public string AssociatedValue10 { get; set; }

        //public PropertyState<SimaticAssociatedAlarmValue> AssociatedValue01
        //{
        //    get
        //    {
        //        return _associatedValue01;
        //    }
        //    set
        //    {
        //        if (!Object.ReferenceEquals(_associatedValue01, value))
        //        {
        //            ChangeMasks |= NodeStateChangeMasks.Children;
        //        }
        //        _associatedValue01 = value;
        //    }
        //}

        //public PropertyState<SimaticAssociatedAlarmValue> AssociatedValue02
        //{
        //    get
        //    {
        //        return _associatedValue02;
        //    }
        //    set
        //    {
        //        if (!Object.ReferenceEquals(_associatedValue02, value))
        //        {
        //            ChangeMasks |= NodeStateChangeMasks.Children;
        //        }
        //        _associatedValue02 = value;
        //    }
        //}

        //public PropertyState<SimaticAssociatedAlarmValue> AssociatedValue03
        //{
        //    get
        //    {
        //        return _associatedValue03;
        //    }
        //    set
        //    {
        //        if (!Object.ReferenceEquals(_associatedValue03, value))
        //        {
        //            ChangeMasks |= NodeStateChangeMasks.Children;
        //        }
        //        _associatedValue03 = value;
        //    }
        //}

        //public PropertyState<SimaticAssociatedAlarmValue> AssociatedValue04
        //{
        //    get
        //    {
        //        return _associatedValue04;
        //    }
        //    set
        //    {
        //        if (!Object.ReferenceEquals(_associatedValue04, value))
        //        {
        //            ChangeMasks |= NodeStateChangeMasks.Children;
        //        }
        //        _associatedValue04 = value;
        //    }
        //}

        //public PropertyState<SimaticAssociatedAlarmValue> AssociatedValue05
        //{
        //    get
        //    {
        //        return _associatedValue05;
        //    }
        //    set
        //    {
        //        if (!Object.ReferenceEquals(_associatedValue05, value))
        //        {
        //            ChangeMasks |= NodeStateChangeMasks.Children;
        //        }
        //        _associatedValue05 = value;
        //    }
        //}

        //public PropertyState<SimaticAssociatedAlarmValue> AssociatedValue06
        //{
        //    get
        //    {
        //        return _associatedValue06;
        //    }
        //    set
        //    {
        //        if (!Object.ReferenceEquals(_associatedValue06, value))
        //        {
        //            ChangeMasks |= NodeStateChangeMasks.Children;
        //        }
        //        _associatedValue06 = value;
        //    }
        //}

        //public PropertyState<SimaticAssociatedAlarmValue> AssociatedValue07
        //{
        //    get
        //    {
        //        return _associatedValue07;
        //    }
        //    set
        //    {
        //        if (!Object.ReferenceEquals(_associatedValue07, value))
        //        {
        //            ChangeMasks |= NodeStateChangeMasks.Children;
        //        }
        //        _associatedValue07 = value;
        //    }
        //}

        //public PropertyState<SimaticAssociatedAlarmValue> AssociatedValue08
        //{
        //    get
        //    {
        //        return _associatedValue08;
        //    }
        //    set
        //    {
        //        if (!Object.ReferenceEquals(_associatedValue08, value))
        //        {
        //            ChangeMasks |= NodeStateChangeMasks.Children;
        //        }
        //        _associatedValue08 = value;
        //    }
        //}

        //public PropertyState<SimaticAssociatedAlarmValue> AssociatedValue09
        //{
        //    get
        //    {
        //        return _associatedValue09;
        //    }
        //    set
        //    {
        //        if (!Object.ReferenceEquals(_associatedValue09, value))
        //        {
        //            ChangeMasks |= NodeStateChangeMasks.Children;
        //        }
        //        _associatedValue09 = value;
        //    }
        //}

        //public PropertyState<SimaticAssociatedAlarmValue> AssociatedValue10
        //{
        //    get
        //    {
        //        return _associatedValue10;
        //    }
        //    set
        //    {
        //        if (!Object.ReferenceEquals(_associatedValue10, value))
        //        {
        //            ChangeMasks |= NodeStateChangeMasks.Children;
        //        }
        //        _associatedValue10 = value;
        //    }
        //}

        public PropertyState<ushort> DisplayClass
        {
            get
            {
                return _displayClass;
            }

            set
            {
                if (!Object.ReferenceEquals(_displayClass, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                _displayClass = value;
            }
        }

        public PropertyState<ushort> GroupId
        {
            get
            {
                return _groupId;
            }

            set
            {
                if (!Object.ReferenceEquals(_groupId, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                _groupId = value;
            }
        }

        public PropertyState<ushort> Id
        {
            get
            {
                return _id;
            }

            set
            {
                if (!Object.ReferenceEquals(_id, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                _id = value;
            }
        }

        public PropertyState<LocalizedText> InfoText
        {
            get
            {
                return _infoText;
            }

            set
            {
                if (!Object.ReferenceEquals(_infoText, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                _infoText = value;
            }
        }

        public PropertyState<int> ProducerId
        {
            get
            {
                return _producerId;
            }

            set
            {
                if (!Object.ReferenceEquals(_producerId, value))
                {
                    ChangeMasks |= NodeStateChangeMasks.Children;
                }

                _producerId = value;
            }
        }

        #endregion

        #region Overridden Methods

        /// <summary>
        /// Populates a list with the children that belong to the node.
        /// </summary>
        /// <param name="context">The context for the system being accessed.</param>
        /// <param name="children">The list of children to populate.</param>
        public override void GetChildren(
            ISystemContext context,
            IList<BaseInstanceState> children)
        {
            if (_additionalText01 != null)
            {
                children.Add(_additionalText01);
            }
            if (_additionalText02 != null)
            {
                children.Add(_additionalText02);
            }
            if (_additionalText03 != null)
            {
                children.Add(_additionalText03);
            }
            if (_additionalText04 != null)
            {
                children.Add(_additionalText04);
            }
            if (_additionalText05 != null)
            {
                children.Add(_additionalText05);
            }
            if (_additionalText06 != null)
            {
                children.Add(_additionalText06);
            }
            if (_additionalText07 != null)
            {
                children.Add(_additionalText07);
            }
            if (_additionalText08 != null)
            {
                children.Add(_additionalText08);
            }
            if (_additionalText09 != null)
            {
                children.Add(_additionalText09);
            }
            //if (_associatedValue01 != null)
            //{
            //    children.Add(_associatedValue01);
            //}
            //if (_associatedValue02 != null)
            //{
            //    children.Add(_associatedValue02);
            //}
            //if (_associatedValue03 != null)
            //{
            //    children.Add(_associatedValue03);
            //}
            //if (_associatedValue04 != null)
            //{
            //    children.Add(_associatedValue04);
            //}
            //if (_associatedValue05 != null)
            //{
            //    children.Add(_associatedValue05);
            //}
            //if (_associatedValue06 != null)
            //{
            //    children.Add(_associatedValue06);
            //}
            //if (_associatedValue07 != null)
            //{
            //    children.Add(_associatedValue07);
            //}
            //if (_associatedValue08 != null)
            //{
            //    children.Add(_associatedValue08);
            //}
            //if (_associatedValue09 != null)
            //{
            //    children.Add(_associatedValue09);
            //}
            //if (_associatedValue10 != null)
            //{
            //    children.Add(_associatedValue10);
            //}
            if (_displayClass != null)
            {
                children.Add(_displayClass);
            }
            if (_groupId != null)
            {
                children.Add(_groupId);
            }
            if (_id != null)
            {
                children.Add(_id);
            }
            if (_infoText != null)
            {
                children.Add(_infoText);
            }
            if (_producerId != null)
            {
                children.Add(_producerId);
            }

            base.GetChildren(context, children);
        }

        /// <summary>
        /// Finds the child with the specified browse name.
        /// </summary>
        protected override BaseInstanceState FindChild(
            ISystemContext context,
            QualifiedName browseName,
            bool createOrReplace,
            BaseInstanceState replacement)
        {
            if (QualifiedName.IsNull(browseName))
            {
                return null;
            }

            BaseInstanceState instance = null;

            switch (browseName.Name)
            {
                case Quickstarts.SimpleEvents.BrowseNames.AdditionalText01:
                {
                    if (createOrReplace)
                    {
                        if (AdditionalText01 == null)
                        {
                            if (replacement == null)
                            {
                                AdditionalText01 = new PropertyState<LocalizedText>(this);
                            }
                            else
                            {
                                AdditionalText01 = (PropertyState<LocalizedText>)replacement;
                            }
                        }
                    }

                    instance = AdditionalText01;
                    break;
                }
                case Quickstarts.SimpleEvents.BrowseNames.AdditionalText02:
                {
                    if (createOrReplace)
                    {
                        if (AdditionalText02 == null)
                        {
                            if (replacement == null)
                            {
                                AdditionalText02 = new PropertyState<LocalizedText>(this);
                            }
                            else
                            {
                                AdditionalText02 = (PropertyState<LocalizedText>)replacement;
                            }
                        }
                    }

                    instance = AdditionalText02;
                    break;
                }
                case Quickstarts.SimpleEvents.BrowseNames.AdditionalText03:
                {
                    if (createOrReplace)
                    {
                        if (AdditionalText03 == null)
                        {
                            if (replacement == null)
                            {
                                AdditionalText03 = new PropertyState<LocalizedText>(this);
                            }
                            else
                            {
                                AdditionalText03 = (PropertyState<LocalizedText>)replacement;
                            }
                        }
                    }
                    instance = AdditionalText03;
                    break;
                }
                case Quickstarts.SimpleEvents.BrowseNames.AdditionalText04:
                {
                    if (createOrReplace)
                    {
                        if (AdditionalText04 == null)
                        {
                            if (replacement == null)
                            {
                                AdditionalText04 = new PropertyState<LocalizedText>(this);
                            }
                            else
                            {
                                AdditionalText04 = (PropertyState<LocalizedText>)replacement;
                            }
                        }
                    }
                    instance = AdditionalText04;
                    break;
                }
                case Quickstarts.SimpleEvents.BrowseNames.AdditionalText05:
                {
                    if (createOrReplace)
                    {
                        if (AdditionalText05 == null)
                        {
                            if (replacement == null)
                            {
                                AdditionalText05 = new PropertyState<LocalizedText>(this);
                            }
                            else
                            {
                                AdditionalText05 = (PropertyState<LocalizedText>)replacement;
                            }
                        }
                    }
                    instance = AdditionalText05;
                    break;
                }
                case Quickstarts.SimpleEvents.BrowseNames.AdditionalText06:
                {
                    if (createOrReplace)
                    {
                        if (AdditionalText06 == null)
                        {
                            if (replacement == null)
                            {
                                AdditionalText06 = new PropertyState<LocalizedText>(this);
                            }
                            else
                            {
                                AdditionalText06 = (PropertyState<LocalizedText>)replacement;
                            }
                        }
                    }
                    instance = AdditionalText06;
                    break;
                }
                case Quickstarts.SimpleEvents.BrowseNames.AdditionalText07:
                {
                    if (createOrReplace)
                    {
                        if (AdditionalText07 == null)
                        {
                            if (replacement == null)
                            {
                                AdditionalText07 = new PropertyState<LocalizedText>(this);
                            }
                            else
                            {
                                AdditionalText07 = (PropertyState<LocalizedText>)replacement;
                            }
                        }
                    }
                    instance = AdditionalText07;
                    break;
                }
                case Quickstarts.SimpleEvents.BrowseNames.AdditionalText08:
                {
                    if (createOrReplace)
                    {
                        if (AdditionalText08 == null)
                        {
                            if (replacement == null)
                            {
                                AdditionalText08 = new PropertyState<LocalizedText>(this);
                            }
                            else
                            {
                                AdditionalText08 = (PropertyState<LocalizedText>)replacement;
                            }
                        }
                    }
                    instance = AdditionalText08;
                    break;
                }
                case Quickstarts.SimpleEvents.BrowseNames.AdditionalText09:
                {
                    if (createOrReplace)
                    {
                        if (AdditionalText09 == null)
                        {
                            if (replacement == null)
                            {
                                AdditionalText09 = new PropertyState<LocalizedText>(this);
                            }
                            else
                            {
                                AdditionalText09 = (PropertyState<LocalizedText>)replacement;
                            }
                        }
                    }
                    instance = AdditionalText09;
                    break;
                }
                //case Quickstarts.SimpleEvents.BrowseNames.AssociatedValue01:
                //{
                //    if (createOrReplace)
                //    {
                //        if (AssociatedValue01 == null)
                //        {
                //            if (replacement == null)
                //            {
                //                AssociatedValue01 = new PropertyState<SimaticAssociatedAlarmValue>(this);
                //            }
                //            else
                //            {
                //                AssociatedValue01 = (PropertyState<SimaticAssociatedAlarmValue>)replacement;
                //            }
                //        }
                //    }
                //    instance = AssociatedValue01;
                //    break;
                //}
                //case Quickstarts.SimpleEvents.BrowseNames.AssociatedValue02:
                //{
                //    if (createOrReplace)
                //    {
                //        if (AssociatedValue02 == null)
                //        {
                //            if (replacement == null)
                //            {
                //                AssociatedValue02 = new PropertyState<SimaticAssociatedAlarmValue>(this);
                //            }
                //            else
                //            {
                //                AssociatedValue02 = (PropertyState<SimaticAssociatedAlarmValue>)replacement;
                //            }
                //        }
                //    }
                //    instance = AssociatedValue02;
                //    break;
                //}
                //case Quickstarts.SimpleEvents.BrowseNames.AssociatedValue03:
                //{
                //    if (createOrReplace)
                //    {
                //        if (AssociatedValue03 == null)
                //        {
                //            if (replacement == null)
                //            {
                //                AssociatedValue03 = new PropertyState<SimaticAssociatedAlarmValue>(this);
                //            }
                //            else
                //            {
                //                AssociatedValue03 = (PropertyState<SimaticAssociatedAlarmValue>)replacement;
                //            }
                //        }
                //    }
                //    instance = AssociatedValue03;
                //    break;
                //}
                //case Quickstarts.SimpleEvents.BrowseNames.AssociatedValue04:
                //{
                //    if (createOrReplace)
                //    {
                //        if (AssociatedValue04 == null)
                //        {
                //            if (replacement == null)
                //            {
                //                AssociatedValue04 = new PropertyState<SimaticAssociatedAlarmValue>(this);
                //            }
                //            else
                //            {
                //                AssociatedValue04 = (PropertyState<SimaticAssociatedAlarmValue>)replacement;
                //            }
                //        }
                //    }
                //    instance = AssociatedValue04;
                //    break;
                //}
                //case Quickstarts.SimpleEvents.BrowseNames.AssociatedValue05:
                //{
                //    if (createOrReplace)
                //    {
                //        if (AssociatedValue05 == null)
                //        {
                //            if (replacement == null)
                //            {
                //                AssociatedValue05 = new PropertyState<SimaticAssociatedAlarmValue>(this);
                //            }
                //            else
                //            {
                //                AssociatedValue05 = (PropertyState<SimaticAssociatedAlarmValue>)replacement;
                //            }
                //        }
                //    }
                //    instance = AssociatedValue05;
                //    break;
                //}
                //case Quickstarts.SimpleEvents.BrowseNames.AssociatedValue06:
                //{
                //    if (createOrReplace)
                //    {
                //        if (AssociatedValue06 == null)
                //        {
                //            if (replacement == null)
                //            {
                //                AssociatedValue06 = new PropertyState<SimaticAssociatedAlarmValue>(this);
                //            }
                //            else
                //            {
                //                AssociatedValue06 = (PropertyState<SimaticAssociatedAlarmValue>)replacement;
                //            }
                //        }
                //    }
                //    instance = AssociatedValue06;
                //    break;
                //}
                //case Quickstarts.SimpleEvents.BrowseNames.AssociatedValue07:
                //{
                //    if (createOrReplace)
                //    {
                //        if (AssociatedValue07 == null)
                //        {
                //            if (replacement == null)
                //            {
                //                AssociatedValue07 = new PropertyState<SimaticAssociatedAlarmValue>(this);
                //            }
                //            else
                //            {
                //                AssociatedValue07 = (PropertyState<SimaticAssociatedAlarmValue>)replacement;
                //            }
                //        }
                //    }
                //    instance = AssociatedValue07;
                //    break;
                //}
                //case Quickstarts.SimpleEvents.BrowseNames.AssociatedValue08:
                //{
                //    if (createOrReplace)
                //    {
                //        if (AssociatedValue08 == null)
                //        {
                //            if (replacement == null)
                //            {
                //                AssociatedValue08 = new PropertyState<SimaticAssociatedAlarmValue>(this);
                //            }
                //            else
                //            {
                //                AssociatedValue08 = (PropertyState<SimaticAssociatedAlarmValue>)replacement;
                //            }
                //        }
                //    }
                //    instance = AssociatedValue08;
                //    break;
                //}
                //case Quickstarts.SimpleEvents.BrowseNames.AssociatedValue09:
                //{
                //    if (createOrReplace)
                //    {
                //        if (AssociatedValue09 == null)
                //        {
                //            if (replacement == null)
                //            {
                //                AssociatedValue09 = new PropertyState<SimaticAssociatedAlarmValue>(this);
                //            }
                //            else
                //            {
                //                AssociatedValue09 = (PropertyState<SimaticAssociatedAlarmValue>)replacement;
                //            }
                //        }
                //    }
                //    instance = AssociatedValue09;
                //    break;
                //}
                //case Quickstarts.SimpleEvents.BrowseNames.AssociatedValue10:
                //{
                //    if (createOrReplace)
                //    {
                //        if (AssociatedValue10 == null)
                //        {
                //            if (replacement == null)
                //            {
                //                AssociatedValue10 = new PropertyState<SimaticAssociatedAlarmValue>(this);
                //            }
                //            else
                //            {
                //                AssociatedValue10 = (PropertyState<SimaticAssociatedAlarmValue>)replacement;
                //            }
                //        }
                //    }
                //    instance = AssociatedValue10;
                //    break;
                //}
                case Quickstarts.SimpleEvents.BrowseNames.DisplayClass:
                {
                    if (createOrReplace)
                    {
                        if (DisplayClass == null)
                        {
                            if (replacement == null)
                            {
                                DisplayClass = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                DisplayClass = (PropertyState<ushort>)replacement;
                            }
                        }
                    }

                    instance = DisplayClass;
                    break;
                }
                case Quickstarts.SimpleEvents.BrowseNames.GroupId:
                {
                    if (createOrReplace)
                    {
                        if (GroupId == null)
                        {
                            if (replacement == null)
                            {
                                GroupId = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                GroupId = (PropertyState<ushort>)replacement;
                            }
                        }
                    }
                    instance = GroupId;
                    break;
                }
                case Quickstarts.SimpleEvents.BrowseNames.Id:
                {
                    if (createOrReplace)
                    {
                        if (Id == null)
                        {
                            if (replacement == null)
                            {
                                Id = new PropertyState<ushort>(this);
                            }
                            else
                            {
                                Id = (PropertyState<ushort>)replacement;
                            }
                        }
                    }

                    instance = Id;
                    break;
                }
                case Quickstarts.SimpleEvents.BrowseNames.InfoText:
                {
                    if (createOrReplace)
                    {
                        if (InfoText == null)
                        {
                            if (replacement == null)
                            {
                                InfoText = new PropertyState<LocalizedText>(this);
                            }
                            else
                            {
                                InfoText = (PropertyState<LocalizedText>)replacement;
                            }
                        }
                    }

                    instance = InfoText;
                    break;
                }
                case Quickstarts.SimpleEvents.BrowseNames.ProducerId:
                {
                    if (createOrReplace)
                    {
                        if (ProducerId == null)
                        {
                            if (replacement == null)
                            {
                                ProducerId = new PropertyState<int>(this);
                            }
                            else
                            {
                                ProducerId = (PropertyState<int>)replacement;
                            }
                        }
                    }
                    instance = ProducerId;
                    break;
                }
            }

            if (instance != null)
            {
                return instance;
            }

            return base.FindChild(context, browseName, createOrReplace, replacement);
        }

        #endregion
    }
}
