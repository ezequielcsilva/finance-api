namespace Finance.Modules.Taxonomy.Domain.Categories;

/// <summary>
/// Categorias padrão para seed lazy por tenant.
/// Os valores persistidos em banco são em português.
/// </summary>
public static class DefaultCategories
{
    public static CategoryType GetTypeForGroup(string group) =>
        string.Equals(group, Income, StringComparison.Ordinal)
            ? CategoryType.Income
            : CategoryType.Expense;

    /// <summary>Categorias para receitas (entradas).</summary>
    public static readonly IReadOnlyList<(string Group, string Name)> AllIncome =
    [
        (Transfers, PocketDeposit),
        (Transfers, PocketWithdraw),
        (Income, Salary),
        (Income, Bonus),
        (Income, Freelance),
        (Income, InvestmentReturns),
        (Income, Other)
    ];

    /// <summary>Categorias para despesas em conta (saídas).</summary>
    public static readonly IReadOnlyList<(string Group, string Name)> AllExpense =
    [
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
        (Transfers, PocketDeposit),
        (Transfers, PocketWithdraw),
        (Transfers, Other),
    (Other, Unclassified)
    ];

    public const string Income = "Receitas";
    public const string Housing = "Moradia";
    public const string Utilities = "Utilidades";
    public const string Transportation = "Transporte";
    public const string Food = "Alimentação";
    public const string Health = "Saúde";
    public const string Insurance = "Seguros";
    public const string Debt = "Dívidas";
    public const string SavingsInvesting = "Reserva e Investimentos";
    public const string Education = "Educação";
    public const string Entertainment = "Lazer";
    public const string PersonalCare = "Cuidados Pessoais";
    public const string GiftsDonations = "Presentes e Doações";
    public const string Taxes = "Impostos";
    public const string Fees = "Taxas";
    public const string Transfers = "Transferências";
    public const string Other = "Outros";

    public const string Salary = "Salário";
    public const string Bonus = "Bonus";
    public const string Freelance = "Freelance";
    public const string InvestmentReturns = "Retorno de Investimentos";
    public const string Rent = "Aluguel";
    public const string Mortgage = "Financiamento";
    public const string PropertyTax = "IPTU";
    public const string Repairs = "Reparos";
    public const string Electricity = "Energia";
    public const string Water = "Água";
    public const string Gas = "Gas";
    public const string Internet = "Internet";
    public const string Phone = "Telefone";
    public const string Fuel = "Combustível";
    public const string PublicTransit = "Transporte Público";
    public const string CarPayment = "Parcela do Carro";
    public const string Maintenance = "Manutenção";
    public const string Tolls = "Pedágios";
    public const string Groceries = "Supermercado";
    public const string Restaurants = "Restaurantes";
    public const string Delivery = "Delivery";
    public const string Doctor = "Médico";
    public const string Pharmacy = "Farmácia";
    public const string Gym = "Academia";
    public const string Auto = "Auto";
    public const string Life = "Vida";
    public const string Home = "Residência";
    public const string CreditCard = "Cartão de Crédito";
    public const string StudentLoan = "Financiamento Estudantil";
    public const string PersonalLoan = "Empréstimo Pessoal";
    public const string EmergencyFund = "Fundo de Emergência";
    public const string Retirement = "Aposentadoria";
    public const string Investments = "Investimentos";
    public const string Tuition = "Mensalidade";
    public const string Books = "Livros";
    public const string Courses = "Cursos";
    public const string Streaming = "Streaming";
    public const string Games = "Jogos";
    public const string Events = "Eventos";
    public const string Hobbies = "Hobbies";
    public const string Haircut = "Corte de Cabelo";
    public const string Toiletries = "Higiene";
    public const string Gifts = "Presentes";
    public const string Charity = "Doações";
    public const string IncomeTax = "Imposto de Renda";
    public const string BankFees = "Taxas Bancárias";
    public const string LateFees = "Multas";
    public const string ProfitDistribution = "Distribuição de Lucros";
    public const string ProLabore = "Pro-labore";
    public const string Reimbursement = "Reembolso";
    public const string Loan = "Empréstimo";
    public const string CreditCardPayment = "Pagamento Fatura Cartão";
    public const string PocketDeposit = "Aporte em Cofrinho";
    public const string PocketWithdraw = "Resgate de Cofrinho";
    public const string Unclassified = "Sem Classificação";
}
