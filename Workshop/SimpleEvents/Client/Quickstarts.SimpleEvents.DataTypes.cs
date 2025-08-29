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

using System;
using Opc.Ua;

namespace Quickstarts.SimpleEvents
{
    //public class SimaticAssociatedAlarmValue : ExtensionObject
    //{
    //    public byte Discriminator { get; set; } // Indicates which field is active

    //    public bool? BooleanValue { get; set; }
    //    public sbyte? SByteValue { get; set; }
    //    public byte? ByteValue { get; set; }
    //    public short? Int16Value { get; set; }
    //    public ushort? UInt16Value { get; set; }
    //    public int? Int32Value { get; set; }
    //    public uint? UInt32Value { get; set; }
    //    public long? Int64Value { get; set; }
    //    public ulong? UInt64Value { get; set; }
    //    public float? FloatValue { get; set; }
    //    public double? DoubleValue { get; set; }
    //    public string StringValue { get; set; }
    //    public DateTime? DateTimeValue { get; set; }

    //    public object GetActiveValue()
    //    {
    //        switch (Discriminator)
    //        {
    //            case 0: return BooleanValue;
    //            case 1: return SByteValue;
    //            case 2: return ByteValue;
    //            case 3: return Int16Value;
    //            case 4: return UInt16Value;
    //            case 5: return Int32Value;
    //            case 6: return UInt32Value;
    //            case 7: return Int64Value;
    //            case 8: return UInt64Value;
    //            case 9: return FloatValue;
    //            case 10: return DoubleValue;
    //            case 11: return StringValue;
    //            case 12: return DateTimeValue;
    //            default: return null;
    //        }
    //    }
    //}

    public class SimaticAssociatedAlarmValue : ExtensionObject
    {
        public SimaticAssociatedAlarmValue()
        {
            var structure = new StructureDefinition { BaseDataType = Opc.Ua.DataTypeIds.Union };
            var field = new StructureField {
                Name = "Invalid",
                Description = new LocalizedText(""),
                DataType = Opc.Ua.DataTypeIds.Boolean,
                ValueRank = ValueRanks.Scalar,
                ArrayDimensions = Array.Empty<uint>(),
                MaxStringLength = 0,
                IsOptional = false
            };
            structure.Fields.Add(field);
            field = new StructureField {
                Name = nameof(Opc.Ua.DataTypeIds.Boolean),
                Description = new LocalizedText(""),
                DataType = Opc.Ua.DataTypeIds.Boolean,
                ValueRank = ValueRanks.Scalar,
                ArrayDimensions = Array.Empty<uint>(),
                MaxStringLength = 0,
                IsOptional = false
            };
            structure.Fields.Add(field);
            field = new StructureField {
                Name = nameof(Opc.Ua.DataTypeIds.Int16),
                Description = new LocalizedText(""),
                DataType = Opc.Ua.DataTypeIds.Int16,
                ValueRank = ValueRanks.Scalar,
                ArrayDimensions = Array.Empty<uint>(),
                MaxStringLength = 0,
                IsOptional = false
            };
            structure.Fields.Add(field);
            field = new StructureField {
                Name = nameof(Opc.Ua.DataTypeIds.Int32),
                Description = new LocalizedText(""),
                DataType = Opc.Ua.DataTypeIds.Int32,
                ValueRank = ValueRanks.Scalar,
                ArrayDimensions = Array.Empty<uint>(),
                MaxStringLength = 0,
                IsOptional = false
            };
            structure.Fields.Add(field);
            field = new StructureField {
                Name = nameof(Opc.Ua.DataTypeIds.Int64),
                Description = new LocalizedText(""),
                DataType = Opc.Ua.DataTypeIds.Int64,
                ValueRank = ValueRanks.Scalar,
                ArrayDimensions = Array.Empty<uint>(),
                MaxStringLength = 0,
                IsOptional = false
            };
            structure.Fields.Add(field);
            field = new StructureField {
                Name = nameof(Opc.Ua.DataTypeIds.SByte),
                Description = new LocalizedText(""),
                DataType = Opc.Ua.DataTypeIds.SByte,
                ValueRank = ValueRanks.Scalar,
                ArrayDimensions = Array.Empty<uint>(),
                MaxStringLength = 0,
                IsOptional = false
            };
            structure.Fields.Add(field);
            field = new StructureField {
                Name = nameof(Opc.Ua.DataTypeIds.Byte),
                Description = new LocalizedText(""),
                DataType = Opc.Ua.DataTypeIds.Byte,
                ValueRank = ValueRanks.Scalar,
                ArrayDimensions = Array.Empty<uint>(),
                MaxStringLength = 0,
                IsOptional = false
            };
            structure.Fields.Add(field);
            field = new StructureField {
                Name = nameof(Opc.Ua.DataTypeIds.UInt16),
                Description = new LocalizedText(""),
                DataType = Opc.Ua.DataTypeIds.UInt16,
                ValueRank = ValueRanks.Scalar,
                ArrayDimensions = Array.Empty<uint>(),
                MaxStringLength = 0,
                IsOptional = false
            };
            structure.Fields.Add(field);
            field = new StructureField {
                Name = nameof(Opc.Ua.DataTypeIds.UInt32),
                Description = new LocalizedText(""),
                DataType = Opc.Ua.DataTypeIds.UInt32,
                ValueRank = ValueRanks.Scalar,
                ArrayDimensions = Array.Empty<uint>(),
                MaxStringLength = 0,
                IsOptional = false
            };
            structure.Fields.Add(field);
            field = new StructureField {
                Name = nameof(Opc.Ua.DataTypeIds.UInt64),
                Description = new LocalizedText(""),
                DataType = Opc.Ua.DataTypeIds.UInt64,
                ValueRank = ValueRanks.Scalar,
                ArrayDimensions = Array.Empty<uint>(),
                MaxStringLength = 0,
                IsOptional = false
            };
            structure.Fields.Add(field);
            field = new StructureField {
                Name = nameof(Opc.Ua.DataTypeIds.Float),
                Description = new LocalizedText(""),
                DataType = Opc.Ua.DataTypeIds.Float,
                ValueRank = ValueRanks.Scalar,
                ArrayDimensions = Array.Empty<uint>(),
                MaxStringLength = 0,
                IsOptional = false
            };
            structure.Fields.Add(field);
            field = new StructureField {
                Name = nameof(Opc.Ua.DataTypeIds.Double),
                Description = new LocalizedText(""),
                DataType = Opc.Ua.DataTypeIds.Double,
                ValueRank = ValueRanks.Scalar,
                ArrayDimensions = Array.Empty<uint>(),
                MaxStringLength = 0,
                IsOptional = false
            };
            structure.Fields.Add(field);
            field = new StructureField {
                Name = nameof(Opc.Ua.DataTypeIds.String),
                Description = new LocalizedText(""),
                DataType = Opc.Ua.DataTypeIds.String,
                ValueRank = ValueRanks.Scalar,
                ArrayDimensions = Array.Empty<uint>(),
                MaxStringLength = 0,
                IsOptional = false
            };
            structure.Fields.Add(field);
        }
    }
}
