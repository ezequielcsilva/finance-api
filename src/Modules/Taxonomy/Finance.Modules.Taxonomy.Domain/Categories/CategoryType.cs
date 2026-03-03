namespace Finance.Modules.Taxonomy.Domain.Categories;

/// <summary>
/// Tipo de lançamento para o qual a categoria se aplica.
/// Income = receitas/entradas; Expense = saídas (conta e cartão de crédito — categorias compartilhadas).
/// </summary>
public enum CategoryType
{
    Expense = 0,
    Income = 1
}
