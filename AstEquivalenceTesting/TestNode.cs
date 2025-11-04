using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AstEquivalenceTesting
{
    using AstEquivalence;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    public sealed class TestNode : IAstNode
    {
        public IAstNode? Parent { get; private set; }
        public IAstNode? FirstChild { get; private set; }
        public IAstNode? NextSibling { get; private set; }
        public IAstNode? PrevSibling { get; private set; }
        public bool IsWhitespaceOrComment { get; }

        private readonly string? _leafText;

        public TestNode(string? leafText = null, bool isWhitespaceOrComment = false)
        {
            this._leafText = leafText;
            this.IsWhitespaceOrComment = isWhitespaceOrComment;
        }

        public void AddChild(TestNode child)
        {
            child.Parent = this;
            if (FirstChild is not TestNode first)
            {
                this.FirstChild = child;
                child.PrevSibling = null;
                child.NextSibling = null;
                return;
            }

            var last = first;
            while (last.NextSibling is TestNode n) last = n;
            last.NextSibling = child;
            child.PrevSibling = last;
            child.NextSibling = null;
        }

        public string GetText()
        {
            if (_leafText is not null) return _leafText;

            var sb = new System.Text.StringBuilder();
            var child = this.FirstChild;
            while (child is not null)
            {
                sb.Append(child.GetText());
                child = child.NextSibling;
            }
            return sb.ToString();
        }
    }

}
