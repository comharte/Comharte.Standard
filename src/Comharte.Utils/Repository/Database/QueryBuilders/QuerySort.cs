namespace Comharte.Utils.Repository.Database.QueryBuilders;

public class QuerySort<TEntity>
{
    private interface ISorter
    {
        public IQueryable<TEntity> Sort(IQueryable<TEntity> query);
    }

    private class Sorter<TKey> : ISorter
    {
        private readonly Expression<Func<TEntity, TKey>> _expression;

        private readonly bool _ascending;

        public Sorter(Expression<Func<TEntity, TKey>> expression, bool ascending)
        {
            _expression = expression;
            _ascending = ascending;
        }

        public IQueryable<TEntity> Sort(IQueryable<TEntity> query)
        {
            if (query is IOrderedQueryable<TEntity> && query.Expression.Type == typeof(IOrderedQueryable<TEntity>))
            {
                query = _ascending ?
                     ((IOrderedQueryable<TEntity>)query).ThenBy(_expression)
                    : ((IOrderedQueryable<TEntity>)query).ThenByDescending(_expression);
            }
            else
            {
                query = _ascending ?
                     query.OrderBy(_expression)
                    : query.OrderByDescending(_expression);
            }

            return query;
        }
    }

    private readonly Dictionary<string, ISorter> _sorters = new Dictionary<string, ISorter>();

    private void Add<TKey>(string code, Expression<Func<TEntity, TKey>> expression, bool ascending)
    {
        if (_sorters.ContainsKey(code))
        {
            throw new ArgumentException(string.Format("Query sorting {0} already exists", code));
        }

        _sorters.Add(code.ToLower(), new Sorter<TKey>(expression, ascending));
    }

    public void Add<TKey>(string code, Expression<Func<TEntity, TKey>> expression)
    {
        Add($"{code}_asc", expression, true);
        Add($"{code}_desc", expression, false);
    }

    private IQueryable<TEntity> Sort(IQueryable<TEntity> query, string code, bool suppressSorterNotFoundException = true)
    {
        if (_sorters.TryGetValue(code.ToLower(), out var sorter))
        {
            query = sorter.Sort(query);
        }
        else if (!suppressSorterNotFoundException)
        {
            throw new ArgumentException(string.Format("Query sorting {0} does not exists", code));
        }

        return query;
    }

    public IQueryable<TEntity> Apply(IQueryable<TEntity> query, Queue<string> codes, bool suppressSorterNotFoundException = true)
    {
        while (codes.Count > 0)
        {
            query = Sort(query, codes.Dequeue(), suppressSorterNotFoundException);
        }

        return query;
    }
}