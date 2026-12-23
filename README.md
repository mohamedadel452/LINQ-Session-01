# LINQ Session 01 — Foundations, Deferred Execution & Practical Assignment (13 Queries)

⚡ **[05 LINQ - Session 01]** Complete C# Console Project ([`LINQ-Assignment01`](./LINQ-Assignment01)) solving 13 real-world LINQ queries on Products & Customers + 10 Interactive HTML Deep-Dive Guides.

---

## 🌐 Interactive Study Guides (Live on GitHub Pages)

👉 **[Open Main Interactive Guide](https://mohamedadel452.github.io/LINQ-Session-01/Study_Guide/00-index.html)**

- 🌐 [00-index.html](https://mohamedadel452.github.io/LINQ-Session-01/Study_Guide/00-index.html)
- 🌐 [01-var-dynamic-and-object.html](https://mohamedadel452.github.io/LINQ-Session-01/Study_Guide/01-var-dynamic-and-object.html)
- 🌐 [02-anonymous-types.html](https://mohamedadel452.github.io/LINQ-Session-01/Study_Guide/02-anonymous-types.html)
- 🌐 [03-linq-foundations-syntax-and-delegates.html](https://mohamedadel452.github.io/LINQ-Session-01/Study_Guide/03-linq-foundations-syntax-and-delegates.html)
- 🌐 [04-deferred-vs-immediate-execution.html](https://mohamedadel452.github.io/LINQ-Session-01/Study_Guide/04-deferred-vs-immediate-execution.html)
- 🌐 [05-filtering-where-and-oftype.html](https://mohamedadel452.github.io/LINQ-Session-01/Study_Guide/05-filtering-where-and-oftype.html)
- 🌐 [06-projection-select-and-selectmany.html](https://mohamedadel452.github.io/LINQ-Session-01/Study_Guide/06-projection-select-and-selectmany.html)
- 🌐 [07-ordering-orderby-thenby-and-reverse.html](https://mohamedadel452.github.io/LINQ-Session-01/Study_Guide/07-ordering-orderby-thenby-and-reverse.html)
- 🌐 [practice.html](https://mohamedadel452.github.io/LINQ-Session-01/Study_Guide/practice.html)
- 🌐 [resources.html](https://mohamedadel452.github.io/LINQ-Session-01/Study_Guide/resources.html)

---

## 💻 Assignment Solutions (`LINQ-Assignment01/Program.cs`)

| Questions | LINQ Operators & Concepts Applied |
| :--- | :--- |
| **Q1, Q4, Q5** | Filtering with `Where` (`Seafood`, price range `10..30`, in-stock `Condiments`). |
| **Q2, Q6** | Projection with `Select`, Materialization with `.ToList()`, and Anonymous Types (`Name`, `Price`, `StockStatus`). |
| **Q3, Q8, Q9, Q12** | Multi-level Sorting with `OrderBy`, `OrderByDescending`, `ThenByDescending`, and `ThenBy(..., StringComparer.OrdinalIgnoreCase)`. |
| **Q7, Q11** | Indexed Projection using `Select((p, index) => ...)` for 1-based numbering. |
| **Q10** | Compound `from c in CustomerList from o in c.Orders` Query Syntax (compiled to `SelectMany`). |
| **Q13** | Filtering + `Reverse().ToList()` preserving reversed original order. |

---

🔗 **Full .NET & Database Engineering Portfolio:** [github.com/mohamedadel452](https://github.com/mohamedadel452)
