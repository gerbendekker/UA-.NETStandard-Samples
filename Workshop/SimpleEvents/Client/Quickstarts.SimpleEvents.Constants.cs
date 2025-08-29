/* ========================================================================
 * Copyright (c) 2005-2021 The OPC Foundation, Inc. All rights reserved.
 *
 * OPC Foundation MIT License 1.00
 *
 * Permission is hereby granted, free of charge, to any person
 * obtaining a copy of this software and associated documentation
 * files (the "Software"), to deal in the Software without
 * restriction, including without limitation the rights to use,
 * copy, modify, merge, publish, distribute, sublicense, and/or sell
 * copies of the Software, and to permit persons to whom the
 * Software is furnished to do so, subject to the following
 * conditions:
 *
 * The above copyright notice and this permission notice shall be
 * included in all copies or substantial portions of the Software.
 * THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
 * EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES
 * OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND
 * NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT
 * HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY,
 * WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING
 * FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR
 * OTHER DEALINGS IN THE SOFTWARE.
 *
 * The complete license agreement can be found here:
 * http://opcfoundation.org/License/MIT/1.00/
 * ======================================================================*/

using Opc.Ua;

namespace Quickstarts.SimpleEvents
{
    /// <summary>
    /// A class that declares constants for all DataTypes in the Model Design.
    /// </summary>
    /// <exclude />
    public static partial class DataTypes
    {
        public const uint SimaticAssociatedAlarmValue = 1809;

    }

    public static partial class DataTypeIds
    {
        /// <summary>
        /// The identifier for the CycleStepDataType DataType.
        /// </summary>
        public static readonly ExpandedNodeId SimaticAssociatedAlarmValue = new ExpandedNodeId(DataTypes.SimaticAssociatedAlarmValue, Namespaces.SiemensEvents);
    }

    /// <summary>
    /// A class that declares constants for all ObjectTypes in the Model Design.
    /// </summary>
    /// <exclude />
    public static partial class ObjectTypes
    {
        public const uint SimaticAlarmConditionType = 1805;
    }

    /// <summary>
    /// A class that declares constants for all ObjectTypes in the Model Design.
    /// </summary>
    /// <exclude />
    public static partial class ObjectTypeIds
    {
        public static readonly ExpandedNodeId SimaticAlarmConditionType = new ExpandedNodeId(ObjectTypes.SimaticAlarmConditionType, Namespaces.SiemensEvents);
        public static readonly NodeId ConditionType = new NodeId(Opc.Ua.ObjectTypes.ConditionType);
    }


    /// <summary>
    /// Declares all of the BrowseNames used in the Model Design.
    /// </summary>
    public static partial class BrowseNames
    {
        public const string AdditionalText01 = "AdditionalText_01";
        public const string AdditionalText02 = "AdditionalText_02";
        public const string AdditionalText03 = "AdditionalText_03";
        public const string AdditionalText04 = "AdditionalText_04";
        public const string AdditionalText05 = "AdditionalText_05";
        public const string AdditionalText06 = "AdditionalText_06";
        public const string AdditionalText07 = "AdditionalText_07";
        public const string AdditionalText08 = "AdditionalText_08";
        public const string AdditionalText09 = "AdditionalText_09";

        public const string AssociatedValue01 = "AssociatedValue_01";
        public const string AssociatedValue02 = "AssociatedValue_02";
        public const string AssociatedValue03 = "AssociatedValue_03";
        public const string AssociatedValue04 = "AssociatedValue_04";
        public const string AssociatedValue05 = "AssociatedValue_05";
        public const string AssociatedValue06 = "AssociatedValue_06";
        public const string AssociatedValue07 = "AssociatedValue_07";
        public const string AssociatedValue08 = "AssociatedValue_08";
        public const string AssociatedValue09 = "AssociatedValue_09";
        public const string AssociatedValue10 = "AssociatedValue_10";


        public const string DisplayClass = "DisplayClass";
        public const string GroupId = "GroupID";
        public const string Id = "ID";
        public const string InfoText = "InfoText";
        public const string ProducerId = "ProducerID";
    }

    /// <summary>
    /// Defines constants for all namespaces referenced by the model design.
    /// </summary>
    public static partial class Namespaces
    {
        public const string SiemensEvents = "http://www.siemens.com/simatic-s7-opcua";
    }
}
