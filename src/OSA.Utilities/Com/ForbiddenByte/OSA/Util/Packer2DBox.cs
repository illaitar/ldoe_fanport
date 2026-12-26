// PORTED_CLASS: Com.ForbiddenByte.OSA.Util.Packer2DBox
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.Util
{
    public class Packer2DBox
    {
        public class Node
        {
            public int depth;
            public global::Com.ForbiddenByte.OSA.Util.Packer2DBox.Node rightNode;
            public global::Com.ForbiddenByte.OSA.Util.Packer2DBox.Node bottomNode;
            public double x;
            public double y;
            public double width;
            public double height;
            public readonly double distFromOrigin;
            public bool isOccupied;

            // PORTED_RVA: 0x903c7c0
            public Node(double x, double y)
            {
                this.x = x;
                this.y = y;
                distFromOrigin = global::System.Math.Sqrt(x * x + y * y);
            }
        }

        public class Box
        {
            public double height;
            public double width;
            public double volume;
            public global::Com.ForbiddenByte.OSA.Util.Packer2DBox.Node position;

            // PORTED_RVA: 0x903c580
            public Box(double width, double height)
            {
                this.height = height;
                this.width = width;
                volume = width * height;
            }
        }

        public enum NodeChoosingStrategy
        {
            MAX_VOLUME = 0,
            MAX_SUM = 1,
            MAX_SIDE = 2,
            ALTERNATING_START_WITH_BOTTOM = 3,
            RIGHT = 4,
            BOTTOM = 5,
            ALTERNATING_START_WITH_RIGHT = 6,
            COUNT_ = 7,
        }

        private global::System.Collections.Generic.List<global::Com.ForbiddenByte.OSA.Util.Packer2DBox.Box> _Boxes;
        private global::Com.ForbiddenByte.OSA.Util.Packer2DBox.Node _RootNode;
        private double _Spacing;
        private bool _AlternatingStrategyBiggerRightNode;
        private bool _AlternatingOtherStrategyBiggerRightNode;
        private double _ContainerWidth;
        private double _ContainerHeight;
        private global::Com.ForbiddenByte.OSA.Util.Packer2DBox.NodeChoosingStrategy _ChoosingStrategy;

        // PORTED_RVA: 0x903c204
        public Packer2DBox(double containerWidth, double containerHeight, double spacing)
        {
            _ContainerWidth = containerWidth;
            _ContainerHeight = containerHeight;
            _Spacing = spacing;
        }

        // PORTED_RVA: 0x903c240
        public void Pack(global::System.Collections.Generic.List<global::Com.ForbiddenByte.OSA.Util.Packer2DBox.Box> boxes, bool sort, global::Com.ForbiddenByte.OSA.Util.Packer2DBox.NodeChoosingStrategy choosingStrategy, out double totalWidth, out double totalHeight)
        {
            _ChoosingStrategy = choosingStrategy;
            _AlternatingStrategyBiggerRightNode = choosingStrategy == global::Com.ForbiddenByte.OSA.Util.Packer2DBox.NodeChoosingStrategy.ALTERNATING_START_WITH_RIGHT;
            _RootNode = new global::Com.ForbiddenByte.OSA.Util.Packer2DBox.Node(0.0, 0.0)
            {
                width = _ContainerWidth,
                height = _ContainerHeight
            };
            _Boxes = boxes;

            if (sort)
            {
                _Boxes.Sort((a, b) =>
                {
                    double maxA = global::System.Math.Max(a.width, a.height);
                    double maxB = global::System.Math.Max(b.width, b.height);
                    return (int)(maxA == maxB ? b.volume - a.volume : maxB - maxA);
                });
            }

            totalWidth = 0.0;
            totalHeight = 0.0;

            foreach (var box in _Boxes)
            {
                global::Com.ForbiddenByte.OSA.Util.Packer2DBox.Node node = null;
                FindNode(_RootNode, box.width, box.height, ref node);
                if (node != null)
                {
                    box.position = SplitNode(node, box.width, box.height);
                    double w = box.position.x + box.width;
                    if (w > totalWidth)
                        totalWidth = w;
                    double h = box.position.y + box.height;
                    if (h > totalHeight)
                        totalHeight = h;
                }
            }
        }

        // PORTED_RVA: 0x903c844
        private void FindNode(global::Com.ForbiddenByte.OSA.Util.Packer2DBox.Node rootNode, double boxWidth, double boxHeight, ref global::Com.ForbiddenByte.OSA.Util.Packer2DBox.Node node)
        {
            if (rootNode.isOccupied)
            {
                FindNode(rootNode.rightNode, boxWidth, boxHeight, ref node);
                FindNode(rootNode.bottomNode, boxWidth, boxHeight, ref node);
            }
            else if (boxWidth <= rootNode.width && boxHeight <= rootNode.height
                && (node == null || rootNode.distFromOrigin < node.distFromOrigin))
            {
                node = rootNode;
            }
        }

        // PORTED_RVA: 0x903c8f0
        private global::Com.ForbiddenByte.OSA.Util.Packer2DBox.Node SplitNode(global::Com.ForbiddenByte.OSA.Util.Packer2DBox.Node node, double boxWidth, double boxHeight)
        {
            node.isOccupied = true;
            double remWidth = node.width - (boxWidth + _Spacing);
            double remHeight = node.height - (boxHeight + _Spacing);

            bool biggerRightNode;
            switch (_ChoosingStrategy)
            {
                case global::Com.ForbiddenByte.OSA.Util.Packer2DBox.NodeChoosingStrategy.MAX_VOLUME:
                    {
                        double right = remWidth * node.height;
                        double bottom = node.width * remHeight;
                        if (right == bottom)
                        {
                            biggerRightNode = _AlternatingOtherStrategyBiggerRightNode;
                            _AlternatingOtherStrategyBiggerRightNode = !_AlternatingOtherStrategyBiggerRightNode;
                        }
                        else
                        {
                            biggerRightNode = right > bottom;
                        }
                        break;
                    }
                case global::Com.ForbiddenByte.OSA.Util.Packer2DBox.NodeChoosingStrategy.MAX_SUM:
                    {
                        double right = remWidth + node.height;
                        double bottom = node.width + remHeight;
                        if (right == bottom)
                        {
                            biggerRightNode = _AlternatingOtherStrategyBiggerRightNode;
                            _AlternatingOtherStrategyBiggerRightNode = !_AlternatingOtherStrategyBiggerRightNode;
                        }
                        else
                        {
                            biggerRightNode = right > bottom;
                        }
                        break;
                    }
                case global::Com.ForbiddenByte.OSA.Util.Packer2DBox.NodeChoosingStrategy.MAX_SIDE:
                    {
                        double right = global::System.Math.Max(remWidth, node.height);
                        double bottom = global::System.Math.Max(node.width, remHeight);
                        if (right == bottom)
                        {
                            biggerRightNode = _AlternatingOtherStrategyBiggerRightNode;
                            _AlternatingOtherStrategyBiggerRightNode = !_AlternatingOtherStrategyBiggerRightNode;
                        }
                        else
                        {
                            biggerRightNode = right > bottom;
                        }
                        break;
                    }
                case global::Com.ForbiddenByte.OSA.Util.Packer2DBox.NodeChoosingStrategy.RIGHT:
                    biggerRightNode = true;
                    break;
                case global::Com.ForbiddenByte.OSA.Util.Packer2DBox.NodeChoosingStrategy.BOTTOM:
                    biggerRightNode = false;
                    break;
                default:
                    biggerRightNode = _AlternatingStrategyBiggerRightNode;
                    _AlternatingStrategyBiggerRightNode = !_AlternatingStrategyBiggerRightNode;
                    break;
            }

            node.rightNode = new global::Com.ForbiddenByte.OSA.Util.Packer2DBox.Node(node.x + boxWidth + _Spacing, node.y)
            {
                depth = node.depth + 1,
                width = remWidth,
                height = biggerRightNode ? node.height : boxHeight
            };
            node.bottomNode = new global::Com.ForbiddenByte.OSA.Util.Packer2DBox.Node(node.x, node.y + boxHeight + _Spacing)
            {
                depth = node.depth + 1,
                width = biggerRightNode ? boxWidth : node.width,
                height = remHeight
            };

            return node;
        }
    }
}
