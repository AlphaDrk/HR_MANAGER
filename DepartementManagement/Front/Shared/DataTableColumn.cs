using System;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;

namespace BlazorApp2.Shared
{
    public class DataTableColumn<TItem>
    {
        public RenderFragment Header { get; set; } = default!;
        public RenderFragment<TItem> Template { get; set; } = default!;
        public bool Sortable { get; set; }
        public Expression<Func<TItem, object>>? SortExpression { get; set; }
    }
}


