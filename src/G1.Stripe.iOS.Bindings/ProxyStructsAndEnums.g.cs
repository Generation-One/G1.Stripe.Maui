using ObjCRuntime;

namespace Stripe;

// The Swift proxy declares every enum as `@objc public enum X: Int`, i.e. NSInteger (64-bit).
// [Native] + `: long` makes the managed side match that width. Without it the enums are 32-bit:
// on Mono the upper half of the register happened to be zero, but on CoreCLR (.NET 11 iOS) it is
// not, and Swift traps with e.g. "unexpected enum case TSPSAddressCollectionMode(rawValue: 4294967297)".

[Native]
public enum TSPSAddressCollectionMode : long
{
    Automatic = 0,
    Never = 1,
    Full = 2
}

[Native]
public enum TSPSCollectionMode : long
{
    Automatic = 0,
    Never = 1,
    Always = 2
}

[Native]
public enum TSPSCardBrand : long
{
    Visa = 0,
    Amex = 1,
    MasterCard = 2,
    Discover = 3,
    Jcb = 4,
    DinersClub = 5,
    UnionPay = 6,
    Unknown = 7
}

[Native]
public enum TSPSPaymentMethodType : long
{
    Card = 0,
    CardPresent = 1,
    Ideal = 2,
    Sepa = 3,
    AUBECSDebit = 4,
    BacsDebit = 5,
    Sofort = 6,
    Upi = 7,
    NetBanking = 8,
    Unknown = 9
}

[Native]
public enum TSPSPaymentSheetResult : long
{
    Completed = 0,
    Canceled = 1,
    Failed = 2
}

[Native]
public enum TSPSUserInterfaceStyle : long
{
    utomatic = 0,
    lwaysLight = 1,
    lwaysDark = 2
}