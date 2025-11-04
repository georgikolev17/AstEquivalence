## AST Equivalence Checker

### Overview
This project implements a **structure-aware AST (Abstract Syntax Tree) equivalence checker** in C#.  
The goal is to determine whether two ASTs represent the same syntactic structure while **ignoring whitespace and comment nodes**.

---

### Assumptions

1. **Tree Representation**
   - Each AST node implements `IAstNode` with references to:
     - `Parent`, `FirstChild`, `NextSibling`, and `PrevSibling`.
   - Leaf nodes contain text (e.g., `"x"`, `"+"`, `"("`), while internal nodes group other nodes.

2. **Whitespace and Comments**
   - Nodes marked as `IsWhitespaceOrComment` are **insignificant**.
   - They should be ignored when comparing structure and content.
   - A subtree containing *only* whitespace or comments is considered **insignificant as a whole**.

3. **Significance**
   - A node is **significant** if its subtree contains at least one non-trivia (non-whitespace/comment) leaf.
   - Internal nodes may still be ignored if they have no significant descendants.

4. **Equivalence Definition**
   - Two ASTs are equivalent if:
     - Their **significant structure** (shape of meaningful nodes) matches.
     - Corresponding **leaf nodes** have identical text.
     - Order of significant siblings is the same.
     - Whitespace-only and comment-only nodes/subtrees are ignored.

---

### Design Approach

#### 1. Precompute Significance
Before comparing, both trees are traversed once to determine which nodes are significant.
This prevents repeatedly traversing subtrees during comparison.

A memoized helper function `HasSignificant(IAstNode node)` uses two hash sets:
- `significant`: nodes known to have at least one meaningful descendant
- `insignificant`: nodes known to contain only trivia

This ensures O(n) complexity for significance analysis.

#### 2. Breadth-First Structural Comparison
Once significance is known, both trees are traversed **in lockstep (BFS)** using queues:
- Corresponding nodes are dequeued and compared.
- If one is a leaf and the other an internal node → not equivalent.
- If both are leaves → their `GetText()` values must match.
- For internal nodes → their significant children counts and order must match.

Only significant nodes are enqueued, so whitespace and comment subtrees are skipped entirely.

#### 3. Structural Awareness
Earlier versions only compared **leaf sequences**, which could incorrectly mark
different tree structures as equivalent if the leaves appeared in the same order.
This was fixed by explicitly comparing internal node hierarchy, ensuring structure
is respected.

---

### Key Insights from Development

- Simply comparing leaf text sequences is insufficient; structure matters.
- Traversing via BFS ensures consistent pairing of corresponding nodes.
- Memoization of significance prevents repeated expensive traversals.
- Edge cases like “trivia-only composites” or “deep trivia chains” require pruning entire subtrees.
- Equality of structure and content must coexist for true AST equivalence.

---

### Complexity
- **Time:** O(n) — each node visited once during significance marking and once during comparison.
- **Space:** O(n) — for memoization and traversal queues.
