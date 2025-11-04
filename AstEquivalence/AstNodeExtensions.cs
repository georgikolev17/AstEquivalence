using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace AstEquivalence
{
    public interface IAstNode
    {
        IAstNode? Parent { get; }
        IAstNode? FirstChild { get; }
        IAstNode? NextSibling { get; }
        IAstNode? PrevSibling { get; }

        bool IsWhitespaceOrComment { get; }

        // returns this node’s text (for leaves)
        // or concatenated text of the subtree
        string GetText();
    }

    public static class AstNodeExtensions
    {
        /// <summary>
        /// Checks if two AST nodes are equivalent
        /// ignoring whitespace/comment tokens.
        /// </summary>
        public static bool IsEquivalentTo(this IAstNode node, IAstNode other)
        {
            // We call significant those nodes whose subtrees contain at least one significant leaf
            // Significant leaves are those that are not whitespace or comment nodes
            var significant = new HashSet<IAstNode>(ReferenceEqualityComparer.Instance);
            var insignificant = new HashSet<IAstNode>(ReferenceEqualityComparer.Instance);
            bool HasSignificant(IAstNode n)
            {
                if (significant.Contains(n)) return true;
                if (insignificant.Contains(n)) return false;

                bool isSig;
                if (n.FirstChild is null)
                {
                    isSig = !n.IsWhitespaceOrComment;
                }
                else
                {
                    isSig = false;
                    for (var c = n.FirstChild; c is not null; c = c.NextSibling)
                        isSig = HasSignificant(c) || isSig;
                }

                (isSig ? significant : insignificant).Add(n);
                return isSig;
            }

            // We record significance of all the nodes
            HasSignificant(node);
            HasSignificant(other);

            // We make sure we add only significant corresponding nodes to the queues
            Queue<IAstNode> thisNodes = new();
            Queue<IAstNode> otherNodes = new();

            bool thisRootSig = significant.Contains(node);
            bool otherRootSig = significant.Contains(other);

            if (thisRootSig != otherRootSig)
            {
                return false;
            }
            if (thisRootSig && otherRootSig)
            {
                thisNodes.Enqueue(node);
                otherNodes.Enqueue(other);
            }

            while (thisNodes.Count > 0 && otherNodes.Count > 0)
            {
                var thisCurr = thisNodes.Dequeue();
                var otherCurr = otherNodes.Dequeue();

                // If one node is internal, and the other is a leaf, the ASTs are not equivalent
                if ((thisCurr.FirstChild == null) != (otherCurr.FirstChild == null))
                {
                    return false;
                }

                // If both nodes are leaves, compare their text
                if (thisCurr.FirstChild == null && otherCurr.FirstChild == null)
                {
                    if (thisCurr.GetText() != otherCurr.GetText())
                    {
                        return false;
                    }
                    continue;
                }
                
                // Collect significant children of both nodes
                var thisChildren = GetSignificantChildren(thisCurr, significant);
                var otherChildren = GetSignificantChildren(otherCurr, significant);

                if (thisChildren.Count != otherChildren.Count)
                {
                    // different number of significant children
                    return false;
                }

                for (int i = 0; i < thisChildren.Count; i++)
                {
                    thisNodes.Enqueue(thisChildren[i]);
                    otherNodes.Enqueue(otherChildren[i]);
                }
            }
            return true;
        }

        private static List<IAstNode> GetSignificantChildren(IAstNode node, HashSet<IAstNode> significant)
        {
            var children = new List<IAstNode>();
            for (var child = node.FirstChild; child is not null; child = child.NextSibling)
            {
                if (significant.Contains(child))
                {
                    children.Add(child);
                }
            }
            return children;
        }
    }
}
