using AstEquivalence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AstEquivalenceTesting
{
    [TestClass]
    public class AstNodeExtensionsTest
    {
        [TestMethod]
        public void IgnoresWhitespaceAndCommentsBetweenTokens()
        {
            // Build: x + y  (with trivia)
            var left = new TestNode(null, false);
            left.AddChild(new TestNode("x", false));
            left.AddChild(new TestNode(" ", true));          // whitespace
            left.AddChild(new TestNode("+", false));
            left.AddChild(new TestNode("\t", true));         // whitespace
            left.AddChild(new TestNode("y", false));

            // Build: x+y (different trivia layout)
            var right = new TestNode(null, false);
            right.AddChild(new TestNode("\n", true));        // whitespace
            right.AddChild(new TestNode("x", false));
            right.AddChild(new TestNode("//c", true));       // comment
            right.AddChild(new TestNode("+", false));
            right.AddChild(new TestNode("y", false));

            Assert.IsTrue(left.IsEquivalentTo(right));
        }

        [TestMethod]
        public void IgnoresTrailingWhitespaceAndComments()
        {
            // Build: x + y  (with trivia)
            var left = new TestNode(null, false);
            left.AddChild(new TestNode("x", false));
            left.AddChild(new TestNode(" ", true));          // whitespace
            left.AddChild(new TestNode("+", false));
            left.AddChild(new TestNode("\t", true));         // whitespace
            left.AddChild(new TestNode("y", false));
            left.AddChild(new TestNode(" ", true));
            left.AddChild(new TestNode(" ", true));
            left.AddChild(new TestNode(" ", true));
            left.AddChild(new TestNode(" ", true));

            // Build: x+y (different trivia layout)
            var right = new TestNode(null, false);
            right.AddChild(new TestNode("\n", true));        // whitespace
            right.AddChild(new TestNode("x", false));
            right.AddChild(new TestNode("//c", true));       // comment
            right.AddChild(new TestNode("+", false));
            right.AddChild(new TestNode("y", false));

            Assert.IsTrue(left.IsEquivalentTo(right));
        }

        [TestMethod]
        public void EquivalentWhenBothTreesAreEmpty()
        {
            var left = new TestNode(null, false);
            var right = new TestNode(null, false);
            Assert.IsTrue(left.IsEquivalentTo(right));
        }

        [TestMethod]
        public void EquivalentWithMultipleLevels()
        {
            // Build: x + y  (with trivia)
            var xplusy = new TestNode(null, false);
            xplusy.AddChild(new TestNode("x", false));
            xplusy.AddChild(new TestNode(" ", true));          // whitespace
            xplusy.AddChild(new TestNode("+", false));
            xplusy.AddChild(new TestNode("\t", true));         // whitespace
            xplusy.AddChild(new TestNode("y", false));
            xplusy.AddChild(new TestNode(" ", true));
            xplusy.AddChild(new TestNode(" ", true));
            xplusy.AddChild(new TestNode(" ", true));
            xplusy.AddChild(new TestNode(" ", true));

            var timesz = new TestNode(null, false);
            timesz.AddChild(xplusy);
            timesz.AddChild(new TestNode(" ", true));          // whitespace
            timesz.AddChild(new TestNode("*", false));
            timesz.AddChild(new TestNode(" ", true));          // whitespace
            timesz.AddChild(new TestNode("z", false));

            // Build: x+y (different trivia layout)
            var xplusyRight = new TestNode(null, false);
            xplusyRight.AddChild(new TestNode("x", false));
            xplusyRight.AddChild(new TestNode("+", false));
            xplusyRight.AddChild(new TestNode("y", false));

            var timeszRight = new TestNode(null, false);
            timeszRight.AddChild(xplusyRight);
            timeszRight.AddChild(new TestNode("*", false));
            timeszRight.AddChild(new TestNode("z", false));

            Assert.IsTrue(timesz.IsEquivalentTo(timeszRight));
        }

        [TestMethod]
        public void EquivalentWhenBothTreesHaveOnlyWhitespace()
        {
            var left = new TestNode(null, false);
            left.AddChild(new TestNode(" ", true));
            left.AddChild(new TestNode(" ", true));
            left.AddChild(new TestNode(" ", true));
            left.AddChild(new TestNode(" ", true));
            left.AddChild(new TestNode(" ", true));
            left.AddChild(new TestNode(" ", true));

            var right = new TestNode(null, false);
            right.AddChild(new TestNode(" ", true));
            right.AddChild(new TestNode(" ", true));
            right.AddChild(new TestNode(" ", true));

            Assert.IsTrue(left.IsEquivalentTo(right));
        }

        [TestMethod]
        public void NotEquivalentWhenSignificantTokenDiffers()
        {
            var left = new TestNode(null, false);
            left.AddChild(new TestNode("x", false));
            left.AddChild(new TestNode("+", false));
            left.AddChild(new TestNode("y", false));

            var right = new TestNode(null, false);
            right.AddChild(new TestNode("x", false));
            right.AddChild(new TestNode("-", false));   // different
            right.AddChild(new TestNode("y", false));

            Assert.IsFalse(left.IsEquivalentTo(right));
        }

        [TestMethod]
        public void NotEquivalentWhenOneSideHasExtraSignificantToken()
        {
            var left = new TestNode(null, false);
            left.AddChild(new TestNode("x", false));
            left.AddChild(new TestNode("+", false));
            left.AddChild(new TestNode("y", false));

            var right = new TestNode(null, false);
            right.AddChild(new TestNode("x", false));
            right.AddChild(new TestNode("+", false));
            right.AddChild(new TestNode("y", false));
            right.AddChild(new TestNode("+", false));   // extra meaningful token
            right.AddChild(new TestNode("z", false));

            Assert.IsFalse(left.IsEquivalentTo(right));
        }

        [TestMethod]
        public void NotEquivalentWhenOrderOfTokensDiffers()
        {
            var left = new TestNode(null, false);
            left.AddChild(new TestNode("x", false));
            left.AddChild(new TestNode("y", false));

            var right = new TestNode(null, false);
            right.AddChild(new TestNode("y", false));
            right.AddChild(new TestNode("x", false));

            Assert.IsFalse(left.IsEquivalentTo(right));
        }

        [TestMethod]
        public void EquivalenceIsReflexiveSymmetricTransitive()
        {
            var t1 = new TestNode(null, false);
            t1.AddChild(new TestNode("x", false));
            t1.AddChild(new TestNode(" ", true));
            t1.AddChild(new TestNode("=", false));
            t1.AddChild(new TestNode(" ", true));
            t1.AddChild(new TestNode("1", false));

            var t2 = new TestNode(null, false);
            t2.AddChild(new TestNode("\n", true));
            t2.AddChild(new TestNode("x", false));
            t2.AddChild(new TestNode("=", false));
            t2.AddChild(new TestNode("1", false));

            var t3 = new TestNode(null, false);
            t3.AddChild(new TestNode("x", false));
            t3.AddChild(new TestNode("=", false));
            t3.AddChild(new TestNode("1", false));

            // Reflexive
            Assert.IsTrue(t1.IsEquivalentTo(t1));

            // Symmetric
            Assert.IsTrue(t1.IsEquivalentTo(t2));
            Assert.IsTrue(t2.IsEquivalentTo(t1));

            // Transitive-ish sanity
            Assert.IsTrue(t1.IsEquivalentTo(t3));
            Assert.IsTrue(t2.IsEquivalentTo(t3));
        }

        [TestMethod]
        public void NotEquivalentWhenStructureDiffersButLeavesMatch()
        {
            // left - x * y + z  vs  right - x * (y + z)
            var leftInner = new TestNode(null, false);
            leftInner.AddChild(new TestNode("x", false));
            leftInner.AddChild(new TestNode("*", false));
            leftInner.AddChild(new TestNode("y", false));

            var left = new TestNode(null, false);
            left.AddChild(leftInner);
            left.AddChild(new TestNode("+", false));
            left.AddChild(new TestNode("z", false));

            var rightInner = new TestNode(null, false);
            rightInner.AddChild(new TestNode("y", false));
            rightInner.AddChild(new TestNode("+", false));
            rightInner.AddChild(new TestNode("z", false));

            var right = new TestNode(null, false);
            right.AddChild(new TestNode("x", false));
            right.AddChild(new TestNode("*", false));
            right.AddChild(rightInner);

            Assert.IsFalse(left.IsEquivalentTo(right));
        }

        [TestMethod]
        public void NotEquivalentWhenGroupingDiffersButLeavesMatch()
        {
            // left:   (x) y          => Node( Node(x), y )
            var leftInner = new TestNode(null, false);
            leftInner.AddChild(new TestNode("x", false));
            var left = new TestNode(null, false);
            left.AddChild(leftInner);
            left.AddChild(new TestNode("y", false));

            // right:  x (y)          => Node( x, Node(y) )
            var rightInner = new TestNode(null, false);
            rightInner.AddChild(new TestNode("y", false));
            var right = new TestNode(null, false);
            right.AddChild(new TestNode("x", false));
            right.AddChild(rightInner);

            Assert.IsFalse(left.IsEquivalentTo(right));
        }

        [TestMethod]
        public void NotEquivalentWithSameInternalAndLeafSequence()
        {
            // These two trees have different structure but will produce the same sequence of nodes
            var leftInner = new TestNode();
            leftInner.AddChild(new TestNode("x"));
            var leftInnerInner = new TestNode();
            leftInnerInner.AddChild(new TestNode("y"));
            leftInner.AddChild(leftInnerInner);
            var left = new TestNode();
            left.AddChild(leftInner);

            var rightInner1 = new TestNode();
            rightInner1.AddChild(new TestNode("x"));
            var rightInner2 = new TestNode();
            rightInner2.AddChild(new TestNode("y"));
            var right = new TestNode();
            right.AddChild(rightInner1);
            right.AddChild(rightInner2);

            Assert.IsFalse(left.IsEquivalentTo(right));
        }

        [TestMethod]
        public void NotEquivalentWhenInternalVsNonWhitespaceLeaf()
        {
            // These two trees have different structure but will produce the same sequence of nodes
            var leftInner = new TestNode();
            leftInner.AddChild(new TestNode(" ", true));
            var left = new TestNode();
            left.AddChild(leftInner);

            var right = new TestNode();
            right.AddChild(new TestNode("x"));

            Assert.IsFalse(left.IsEquivalentTo(right));
            Assert.IsFalse(right.IsEquivalentTo(left));
        }

        [TestMethod]
        public void TriviaOnlyCompositeBetweenSiblingsIsIgnored()
        {
            // left: x [ (ws-only) ] y
            var wsOnly = new TestNode(null, false);
            wsOnly.AddChild(new TestNode(" ", true));
            wsOnly.AddChild(new TestNode("\t", true));

            var left = new TestNode(null, false);
            left.AddChild(new TestNode("x", false));
            left.AddChild(wsOnly);
            left.AddChild(new TestNode("y", false));

            // right: x y
            var right = new TestNode(null, false);
            right.AddChild(new TestNode("x", false));
            right.AddChild(new TestNode("y", false));

            Assert.IsTrue(left.IsEquivalentTo(right));
        }

        [TestMethod]
        public void DeepTriviaOnlyChainIsIgnored()
        {
            // left: x -> [A -> B -> C] where C has only trivia
            var c = new TestNode(null, false);
            c.AddChild(new TestNode("/*c*/", true));

            var b = new TestNode(null, false);
            b.AddChild(c);

            var a = new TestNode(null, false);
            a.AddChild(b);

            var left = new TestNode(null, false);
            left.AddChild(new TestNode("x", false));
            left.AddChild(a);
            left.AddChild(new TestNode("y", false));

            // right: x y
            var right = new TestNode(null, false);
            right.AddChild(new TestNode("x", false));
            right.AddChild(new TestNode("y", false));

            Assert.IsTrue(left.IsEquivalentTo(right));
        }

        [TestMethod]
        public void NotEquivalentWhenLeafVsCompositeWithSameLeaf()
        {
            // left: [ x ]
            var left = new TestNode(null, false);
            left.AddChild(new TestNode("x", false));

            // right: [ Node(x) ]
            var inner = new TestNode(null, false);
            inner.AddChild(new TestNode("x", false));
            var right = new TestNode(null, false);
            right.AddChild(inner);

            Assert.IsFalse(left.IsEquivalentTo(right));
        }

        [TestMethod]
        public void NotEquivalentWhenSiblingOrderDiffersWithThreeChildren()
        {
            // left: a b c
            var left = new TestNode(null, false);
            left.AddChild(new TestNode("a", false));
            left.AddChild(new TestNode("b", false));
            left.AddChild(new TestNode("c", false));

            // right: a c b  (swap last two)
            var right = new TestNode(null, false);
            right.AddChild(new TestNode("a", false));
            right.AddChild(new TestNode("c", false));
            right.AddChild(new TestNode("b", false));

            Assert.IsFalse(left.IsEquivalentTo(right));
        }

        [TestMethod]
        public void NotEquivalentWhenExtraSignificantDeepRight()
        {
            // left: x + y
            var left = new TestNode(null, false);
            left.AddChild(new TestNode("x", false));
            left.AddChild(new TestNode("+", false));
            left.AddChild(new TestNode("y", false));

            // right: x + (y z)  (extra significant 'z' nested)
            var inner = new TestNode(null, false);
            inner.AddChild(new TestNode("y", false));
            inner.AddChild(new TestNode("z", false));
            var right = new TestNode(null, false);
            right.AddChild(new TestNode("x", false));
            right.AddChild(new TestNode("+", false));
            right.AddChild(inner);

            Assert.IsFalse(left.IsEquivalentTo(right));
        }

        [TestMethod]
        public void NotEquivalentWhenChildCountsDifferAfterPruning()
        {
            // left: [ a , (ws-only) , b ]  -> significant children: a, b (count=2)
            var wsOnly = new TestNode(null, false);
            wsOnly.AddChild(new TestNode(" ", true));

            var left = new TestNode(null, false);
            left.AddChild(new TestNode("a", false));
            left.AddChild(wsOnly);
            left.AddChild(new TestNode("b", false));

            // right: [ a ]  -> significant children: a (count=1)
            var right = new TestNode(null, false);
            right.AddChild(new TestNode("a", false));

            Assert.IsFalse(left.IsEquivalentTo(right));
        }

        [TestMethod]
        public void NotEquivalentWhenParenthesizedVsUnparenthesizedWithParensTokens()
        {
            // If you model '(' and ')' as significant tokens, this should differ.
            // left: a * ( b + c )
            var inner = new TestNode(null, false);
            inner.AddChild(new TestNode("(", false));
            inner.AddChild(new TestNode("b", false));
            inner.AddChild(new TestNode("+", false));
            inner.AddChild(new TestNode("c", false));
            inner.AddChild(new TestNode(")", false));
            var left = new TestNode(null, false);
            left.AddChild(new TestNode("a", false));
            left.AddChild(new TestNode("*", false));
            left.AddChild(inner);

            // right: a * b + c
            var right = new TestNode(null, false);
            right.AddChild(new TestNode("a", false));
            right.AddChild(new TestNode("*", false));
            right.AddChild(new TestNode("b", false));
            right.AddChild(new TestNode("+", false));
            right.AddChild(new TestNode("c", false));

            Assert.IsFalse(left.IsEquivalentTo(right));
        }

        [TestMethod]
        public void NotEquivalentWhenWrappedInExtraCompositeSingleChild()
        {
            // left: Node(a,b)
            var left = new TestNode(null, false);
            left.AddChild(new TestNode("a", false));
            left.AddChild(new TestNode("b", false));

            // right: Node( Node(a,b) )
            var inner = new TestNode(null, false);
            inner.AddChild(new TestNode("a", false));
            inner.AddChild(new TestNode("b", false));
            var right = new TestNode(null, false);
            right.AddChild(inner);

            Assert.IsFalse(left.IsEquivalentTo(right));
        }
    }
}
