using PA.UnitSystemConverter.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace PA.UnitSystemConverter.Demo.Nuget.Model.Records;

[Convertible]
public partial record House(
    [ConvertibleCollection]
    [CollectionTypeCaster<EnumerableCaster<IRoom>>]
    [TypeCaster<RoomCaster>]
    IEnumerable<IRoom?>? Rooms ,

    [ConvertibleValueCollection<KilometerToMileConversion>]
    IEnumerable<double?>? DistanceToCoffeshops,

    [ConvertibleProperty]
    Person? Landlord);
