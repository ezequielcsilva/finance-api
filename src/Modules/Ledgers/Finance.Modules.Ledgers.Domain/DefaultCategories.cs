namespace Finance.Modules.Ledgers.Domain;

/// <summary>
/// Default categories (boas práticas educação financeira americana).
/// Seed lazy por tenant.
/// </summary>
public static class DefaultCategories
{
    public static readonly IReadOnlyList<(string Group, string Name)> All =
    [
        (Income, Salary),
        (Income, Bonus),
        (Income, Freelance),
        (Income, InvestmentReturns),
        (Income, Other),
        (Housing, Rent),
        (Housing, Mortgage),
        (Housing, PropertyTax),
        (Housing, Repairs),
        (Housing, Other),
        (Utilities, Electricity),
        (Utilities, Water),
        (Utilities, Gas),
        (Utilities, Internet),
        (Utilities, Phone),
        (Utilities, Other),
        (Transportation, Fuel),
        (Transportation, PublicTransit),
        (Transportation, CarPayment),
        (Transportation, Maintenance),
        (Transportation, Tolls),
        (Transportation, Other),
        (Food, Groceries),
        (Food, Restaurants),
        (Food, Delivery),
        (Food, Other),
        (Health, Doctor),
        (Health, Pharmacy),
        (Health, Insurance),
        (Health, Gym),
        (Health, Other),
        (Insurance, Health),
        (Insurance, Auto),
        (Insurance, Life),
        (Insurance, Home),
        (Insurance, Other),
        (Debt, CreditCard),
        (Debt, StudentLoan),
        (Debt, PersonalLoan),
        (Debt, Other),
        (SavingsInvesting, EmergencyFund),
        (SavingsInvesting, Retirement),
        (SavingsInvesting, Investments),
        (SavingsInvesting, Other),
        (Education, Tuition),
        (Education, Books),
        (Education, Courses),
        (Education, Other),
        (Entertainment, Streaming),
        (Entertainment, Games),
        (Entertainment, Events),
        (Entertainment, Hobbies),
        (Entertainment, Other),
        (PersonalCare, Haircut),
        (PersonalCare, Toiletries),
        (PersonalCare, Other),
        (GiftsDonations, Gifts),
        (GiftsDonations, Charity),
        (GiftsDonations, Other),
        (Taxes, IncomeTax),
        (Taxes, PropertyTax),
        (Taxes, Other),
        (Fees, BankFees),
        (Fees, LateFees),
        (Fees, Other),
        (Transfers, ProfitDistribution),
        (Transfers, ProLabore),
        (Transfers, Reimbursement),
        (Transfers, Loan),
        (Transfers, CreditCardPayment),
        (Transfers, Other),
        (Other, Unclassified)
    ];

    public const string Income = "Income";
    public const string Housing = "Housing";
    public const string Utilities = "Utilities";
    public const string Transportation = "Transportation";
    public const string Food = "Food";
    public const string Health = "Health";
    public const string Insurance = "Insurance";
    public const string Debt = "Debt";
    public const string SavingsInvesting = "SavingsInvesting";
    public const string Education = "Education";
    public const string Entertainment = "Entertainment";
    public const string PersonalCare = "PersonalCare";
    public const string GiftsDonations = "GiftsDonations";
    public const string Taxes = "Taxes";
    public const string Fees = "Fees";
    public const string Transfers = "Transfers";
    public const string Other = "Other";

    public const string Salary = "Salary";
    public const string Bonus = "Bonus";
    public const string Freelance = "Freelance";
    public const string InvestmentReturns = "InvestmentReturns";
    public const string Rent = "Rent";
    public const string Mortgage = "Mortgage";
    public const string PropertyTax = "PropertyTax";
    public const string Repairs = "Repairs";
    public const string Electricity = "Electricity";
    public const string Water = "Water";
    public const string Gas = "Gas";
    public const string Internet = "Internet";
    public const string Phone = "Phone";
    public const string Fuel = "Fuel";
    public const string PublicTransit = "PublicTransit";
    public const string CarPayment = "CarPayment";
    public const string Maintenance = "Maintenance";
    public const string Tolls = "Tolls";
    public const string Groceries = "Groceries";
    public const string Restaurants = "Restaurants";
    public const string Delivery = "Delivery";
    public const string Doctor = "Doctor";
    public const string Pharmacy = "Pharmacy";
    public const string Gym = "Gym";
    public const string Auto = "Auto";
    public const string Life = "Life";
    public const string Home = "Home";
    public const string CreditCard = "CreditCard";
    public const string StudentLoan = "StudentLoan";
    public const string PersonalLoan = "PersonalLoan";
    public const string EmergencyFund = "EmergencyFund";
    public const string Retirement = "Retirement";
    public const string Investments = "Investments";
    public const string Tuition = "Tuition";
    public const string Books = "Books";
    public const string Courses = "Courses";
    public const string Streaming = "Streaming";
    public const string Games = "Games";
    public const string Events = "Events";
    public const string Hobbies = "Hobbies";
    public const string Haircut = "Haircut";
    public const string Toiletries = "Toiletries";
    public const string Gifts = "Gifts";
    public const string Charity = "Charity";
    public const string IncomeTax = "IncomeTax";
    public const string BankFees = "BankFees";
    public const string LateFees = "LateFees";
    public const string ProfitDistribution = "ProfitDistribution";
    public const string ProLabore = "ProLabore";
    public const string Reimbursement = "Reimbursement";
    public const string Loan = "Loan";
    public const string CreditCardPayment = "CreditCardPayment";
    public const string Unclassified = "Unclassified";
}
