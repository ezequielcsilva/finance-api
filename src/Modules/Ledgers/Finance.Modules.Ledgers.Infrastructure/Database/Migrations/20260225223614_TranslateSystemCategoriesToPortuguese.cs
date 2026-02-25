using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Modules.Ledgers.Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class TranslateSystemCategoriesToPortuguese : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            UPDATE ledger.categories
            SET "group" = CASE "group"
                WHEN 'Income' THEN 'Receitas'
                WHEN 'Housing' THEN 'Moradia'
                WHEN 'Utilities' THEN 'Utilidades'
                WHEN 'Transportation' THEN 'Transporte'
                WHEN 'Food' THEN 'Alimentação'
                WHEN 'Health' THEN 'Saúde'
                WHEN 'Insurance' THEN 'Seguros'
                WHEN 'Debt' THEN 'Dívidas'
                WHEN 'SavingsInvesting' THEN 'Reserva e Investimentos'
                WHEN 'Education' THEN 'Educação'
                WHEN 'Entertainment' THEN 'Lazer'
                WHEN 'PersonalCare' THEN 'Cuidados Pessoais'
                WHEN 'GiftsDonations' THEN 'Presentes e Doações'
                WHEN 'Taxes' THEN 'Impostos'
                WHEN 'Fees' THEN 'Taxas'
                WHEN 'Transfers' THEN 'Transferências'
                WHEN 'Alimentacao' THEN 'Alimentação'
                WHEN 'Saude' THEN 'Saúde'
                WHEN 'Dividas' THEN 'Dívidas'
                WHEN 'Educacao' THEN 'Educação'
                WHEN 'Presentes e Doacoes' THEN 'Presentes e Doações'
                WHEN 'Transferencias' THEN 'Transferências'
                WHEN 'Other' THEN 'Outros'
                ELSE "group"
            END
            WHERE is_system = true;
            """);

        migrationBuilder.Sql(
            """
            UPDATE ledger.categories
            SET "name" = CASE "name"
                WHEN 'Salary' THEN 'Salário'
                WHEN 'InvestmentReturns' THEN 'Retorno de Investimentos'
                WHEN 'Rent' THEN 'Aluguel'
                WHEN 'Mortgage' THEN 'Financiamento'
                WHEN 'PropertyTax' THEN 'IPTU'
                WHEN 'Repairs' THEN 'Reparos'
                WHEN 'Electricity' THEN 'Energia'
                WHEN 'Water' THEN 'Água'
                WHEN 'Phone' THEN 'Telefone'
                WHEN 'Fuel' THEN 'Combustível'
                WHEN 'PublicTransit' THEN 'Transporte Público'
                WHEN 'CarPayment' THEN 'Parcela do Carro'
                WHEN 'Maintenance' THEN 'Manutenção'
                WHEN 'Tolls' THEN 'Pedágios'
                WHEN 'Groceries' THEN 'Supermercado'
                WHEN 'Restaurants' THEN 'Restaurantes'
                WHEN 'Doctor' THEN 'Médico'
                WHEN 'Pharmacy' THEN 'Farmácia'
                WHEN 'Gym' THEN 'Academia'
                WHEN 'Life' THEN 'Vida'
                WHEN 'Home' THEN 'Residência'
                WHEN 'CreditCard' THEN 'Cartão de Crédito'
                WHEN 'StudentLoan' THEN 'Financiamento Estudantil'
                WHEN 'PersonalLoan' THEN 'Empréstimo Pessoal'
                WHEN 'EmergencyFund' THEN 'Fundo de Emergência'
                WHEN 'Retirement' THEN 'Aposentadoria'
                WHEN 'Tuition' THEN 'Mensalidade'
                WHEN 'Books' THEN 'Livros'
                WHEN 'Courses' THEN 'Cursos'
                WHEN 'Games' THEN 'Jogos'
                WHEN 'Events' THEN 'Eventos'
                WHEN 'Haircut' THEN 'Corte de Cabelo'
                WHEN 'Toiletries' THEN 'Higiene'
                WHEN 'Gifts' THEN 'Presentes'
                WHEN 'Charity' THEN 'Doações'
                WHEN 'IncomeTax' THEN 'Imposto de Renda'
                WHEN 'BankFees' THEN 'Taxas Bancárias'
                WHEN 'LateFees' THEN 'Multas'
                WHEN 'ProfitDistribution' THEN 'Distribuição de Lucros'
                WHEN 'ProLabore' THEN 'Pro-labore'
                WHEN 'Loan' THEN 'Empréstimo'
                WHEN 'CreditCardPayment' THEN 'Pagamento Fatura Cartão'
                WHEN 'Unclassified' THEN 'Sem Classificação'
                WHEN 'Salario' THEN 'Salário'
                WHEN 'Agua' THEN 'Água'
                WHEN 'Combustivel' THEN 'Combustível'
                WHEN 'Transporte Publico' THEN 'Transporte Público'
                WHEN 'Manutencao' THEN 'Manutenção'
                WHEN 'Pedagios' THEN 'Pedágios'
                WHEN 'Medico' THEN 'Médico'
                WHEN 'Farmacia' THEN 'Farmácia'
                WHEN 'Residencia' THEN 'Residência'
                WHEN 'Cartao de Credito' THEN 'Cartão de Crédito'
                WHEN 'Emprestimo Pessoal' THEN 'Empréstimo Pessoal'
                WHEN 'Fundo de Emergencia' THEN 'Fundo de Emergência'
                WHEN 'Doacoes' THEN 'Doações'
                WHEN 'Taxas Bancarias' THEN 'Taxas Bancárias'
                WHEN 'Distribuicao de Lucros' THEN 'Distribuição de Lucros'
                WHEN 'Emprestimo' THEN 'Empréstimo'
                WHEN 'Pagamento Fatura Cartao' THEN 'Pagamento Fatura Cartão'
                WHEN 'Sem Classificacao' THEN 'Sem Classificação'
                WHEN 'Other' THEN 'Outros'
                ELSE "name"
            END
            WHERE is_system = true;
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            UPDATE ledger.categories
            SET "group" = CASE "group"
                WHEN 'Receitas' THEN 'Income'
                WHEN 'Moradia' THEN 'Housing'
                WHEN 'Utilidades' THEN 'Utilities'
                WHEN 'Transporte' THEN 'Transportation'
                WHEN 'Alimentação' THEN 'Food'
                WHEN 'Saúde' THEN 'Health'
                WHEN 'Seguros' THEN 'Insurance'
                WHEN 'Dívidas' THEN 'Debt'
                WHEN 'Reserva e Investimentos' THEN 'SavingsInvesting'
                WHEN 'Educação' THEN 'Education'
                WHEN 'Lazer' THEN 'Entertainment'
                WHEN 'Cuidados Pessoais' THEN 'PersonalCare'
                WHEN 'Presentes e Doações' THEN 'GiftsDonations'
                WHEN 'Impostos' THEN 'Taxes'
                WHEN 'Taxas' THEN 'Fees'
                WHEN 'Transferências' THEN 'Transfers'
                WHEN 'Alimentacao' THEN 'Food'
                WHEN 'Saude' THEN 'Health'
                WHEN 'Dividas' THEN 'Debt'
                WHEN 'Educacao' THEN 'Education'
                WHEN 'Presentes e Doacoes' THEN 'GiftsDonations'
                WHEN 'Transferencias' THEN 'Transfers'
                WHEN 'Outros' THEN 'Other'
                ELSE "group"
            END
            WHERE is_system = true;
            """);

        migrationBuilder.Sql(
            """
            UPDATE ledger.categories
            SET "name" = CASE "name"
                WHEN 'Salário' THEN 'Salary'
                WHEN 'Retorno de Investimentos' THEN 'InvestmentReturns'
                WHEN 'Aluguel' THEN 'Rent'
                WHEN 'Financiamento' THEN 'Mortgage'
                WHEN 'IPTU' THEN 'PropertyTax'
                WHEN 'Reparos' THEN 'Repairs'
                WHEN 'Energia' THEN 'Electricity'
                WHEN 'Água' THEN 'Water'
                WHEN 'Telefone' THEN 'Phone'
                WHEN 'Combustível' THEN 'Fuel'
                WHEN 'Transporte Público' THEN 'PublicTransit'
                WHEN 'Parcela do Carro' THEN 'CarPayment'
                WHEN 'Manutenção' THEN 'Maintenance'
                WHEN 'Pedágios' THEN 'Tolls'
                WHEN 'Supermercado' THEN 'Groceries'
                WHEN 'Restaurantes' THEN 'Restaurants'
                WHEN 'Médico' THEN 'Doctor'
                WHEN 'Farmácia' THEN 'Pharmacy'
                WHEN 'Academia' THEN 'Gym'
                WHEN 'Vida' THEN 'Life'
                WHEN 'Residência' THEN 'Home'
                WHEN 'Cartão de Crédito' THEN 'CreditCard'
                WHEN 'Financiamento Estudantil' THEN 'StudentLoan'
                WHEN 'Empréstimo Pessoal' THEN 'PersonalLoan'
                WHEN 'Fundo de Emergência' THEN 'EmergencyFund'
                WHEN 'Aposentadoria' THEN 'Retirement'
                WHEN 'Mensalidade' THEN 'Tuition'
                WHEN 'Livros' THEN 'Books'
                WHEN 'Cursos' THEN 'Courses'
                WHEN 'Jogos' THEN 'Games'
                WHEN 'Eventos' THEN 'Events'
                WHEN 'Corte de Cabelo' THEN 'Haircut'
                WHEN 'Higiene' THEN 'Toiletries'
                WHEN 'Presentes' THEN 'Gifts'
                WHEN 'Doações' THEN 'Charity'
                WHEN 'Imposto de Renda' THEN 'IncomeTax'
                WHEN 'Taxas Bancárias' THEN 'BankFees'
                WHEN 'Multas' THEN 'LateFees'
                WHEN 'Distribuição de Lucros' THEN 'ProfitDistribution'
                WHEN 'Pro-labore' THEN 'ProLabore'
                WHEN 'Empréstimo' THEN 'Loan'
                WHEN 'Pagamento Fatura Cartão' THEN 'CreditCardPayment'
                WHEN 'Sem Classificação' THEN 'Unclassified'
                WHEN 'Salario' THEN 'Salary'
                WHEN 'Agua' THEN 'Water'
                WHEN 'Combustivel' THEN 'Fuel'
                WHEN 'Transporte Publico' THEN 'PublicTransit'
                WHEN 'Manutencao' THEN 'Maintenance'
                WHEN 'Pedagios' THEN 'Tolls'
                WHEN 'Medico' THEN 'Doctor'
                WHEN 'Farmacia' THEN 'Pharmacy'
                WHEN 'Residencia' THEN 'Home'
                WHEN 'Cartao de Credito' THEN 'CreditCard'
                WHEN 'Emprestimo Pessoal' THEN 'PersonalLoan'
                WHEN 'Fundo de Emergencia' THEN 'EmergencyFund'
                WHEN 'Doacoes' THEN 'Charity'
                WHEN 'Taxas Bancarias' THEN 'BankFees'
                WHEN 'Distribuicao de Lucros' THEN 'ProfitDistribution'
                WHEN 'Emprestimo' THEN 'Loan'
                WHEN 'Pagamento Fatura Cartao' THEN 'CreditCardPayment'
                WHEN 'Sem Classificacao' THEN 'Unclassified'
                WHEN 'Outros' THEN 'Other'
                ELSE "name"
            END
            WHERE is_system = true;
            """);
    }
}
