#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB2_TexturePackerRegular : MB2_TexturePacker
    {
        private class ProbeResult
        {
            public int w;
            public int h;
            public int outW;
            public int outH;
            public Node root;
            public bool largerOrEqualToMaxDim;
            public float efficiency;
            public float squareness;
            public float totalAtlasArea;
            public int numAtlases;

            // PORTED_RVA: 0x8d1d65c
            public void Set(int ww, int hh, int outw, int outh, Node r, bool fits, float e, float sq)
            {
                w = ww;
                h = hh;
                outW = outw;
                outH = outh;
                root = r;
                largerOrEqualToMaxDim = fits;
                efficiency = e;
                squareness = sq;
            }

            // PORTED_RVA: 0x8d209ac
            public float GetScore(bool doPowerOfTwoScore)
            {
                float fitsScore = largerOrEqualToMaxDim ? 1f : 0f;
                if (doPowerOfTwoScore)
                {
                    return fitsScore * 2f + efficiency;
                }
                return squareness + 2f * efficiency + fitsScore;
            }

            // PORTED_RVA: 0x8d209a4
            public ProbeResult()
            {
            }
        }

        internal class Node
        {
            internal NodeType isFullAtlas;
            internal Node[] child = new Node[2];
            internal PixRect r;
            internal Image img;
            private ProbeResult bestRoot;

            // PORTED_RVA: 0x8d1d128
            internal Node(NodeType rootType)
            {
                isFullAtlas = rootType;
            }

            // PORTED_RVA: 0x8d209e4
            private bool isLeaf()
            {
                if (child[0] == null || child[1] == null)
                {
                    return true;
                }
                return false;
            }

            // PORTED_RVA: 0x8d1d1a0
            internal Node Insert(Image im, bool handed)
            {
                int i0;
                int i1;
                if (handed)
                {
                    i0 = 0;
                    i1 = 1;
                }
                else
                {
                    i0 = 1;
                    i1 = 0;
                }
                if (!isLeaf())
                {
                    Node newNode = child[i0].Insert(im, handed);
                    if (newNode != null)
                    {
                        return newNode;
                    }
                    return child[i1].Insert(im, handed);
                }
                if (img != null)
                {
                    return null;
                }
                if (r.w < im.w || r.h < im.h)
                {
                    return null;
                }
                if (r.w == im.w && r.h == im.h)
                {
                    img = im;
                    return this;
                }
                child[i0] = new Node(NodeType.regular);
                child[i1] = new Node(NodeType.regular);
                int dw = r.w - im.w;
                int dh = r.h - im.h;
                if (dw > dh)
                {
                    child[i0].r = new PixRect(r.x, r.y, im.w, r.h);
                    child[i1].r = new PixRect(r.x + im.w, r.y, r.w - im.w, r.h);
                }
                else
                {
                    child[i0].r = new PixRect(r.x, r.y, r.w, im.h);
                    child[i1].r = new PixRect(r.x, r.y + im.h, r.w, r.h - im.h);
                }
                return child[i0].Insert(im, handed);
            }
        }

        private ProbeResult bestRoot;

        // PORTED_RVA: 0x8d1ca34
        private static void flattenTree(Node r, List<Image> putHere)
        {
            if (r.img != null)
            {
                r.img.x = r.r.x;
                r.img.y = r.r.y;
                putHere.Add(r.img);
            }
            if (r.child[0] != null)
            {
                flattenTree(r.child[0], putHere);
            }
            if (r.child[1] != null)
            {
                flattenTree(r.child[1], putHere);
            }
        }

        // PORTED_RVA: 0x8d1cb34
        private bool ProbeSingleAtlas(Image[] imgsToAdd, int idealAtlasW, int idealAtlasH, float imgArea, int maxAtlasDimX, int maxAtlasDimY, ProbeResult pr)
        {
            Node root = new Node(NodeType.maxDim);
            root.r = new PixRect(0, 0, idealAtlasW, idealAtlasH);
            for (int i = 0; i < imgsToAdd.Length; i++)
            {
                if (root.Insert(imgsToAdd[i], false) == null)
                {
                    return false;
                }
                if (i == imgsToAdd.Length - 1)
                {
                    int extentX = 0;
                    int extentY = 0;
                    GetExtent(root, ref extentX, ref extentY);
                    int outW = extentX;
                    int outH = extentY;
                    bool fits;
                    float e;
                    float sq;
                    if (atlasMustBePowerOfTwo)
                    {
                        outW = Mathf.Min(CeilToNearestPowerOfTwo(outW), maxAtlasDimX);
                        outH = Mathf.Min(CeilToNearestPowerOfTwo(outH), maxAtlasDimY);
                        if (outH < outW / 2)
                        {
                            outH = outW / 2;
                        }
                        if (outW < outH / 2)
                        {
                            outW = outH / 2;
                        }
                        fits = extentX <= maxAtlasDimX && extentY <= maxAtlasDimY;
                        float sx = Mathf.Max(1f, (float)extentX / (float)maxAtlasDimX);
                        float sy = Mathf.Max(1f, (float)extentY / (float)maxAtlasDimY);
                        float area = (float)outW * (float)outH * sx * sy;
                        e = 1f - (area - imgArea) / area;
                        sq = 1f;
                    }
                    else
                    {
                        e = 1f - ((float)(extentX * extentY) - imgArea) / (float)(extentX * extentY);
                        if (extentX < extentY)
                        {
                            sq = (float)extentX / (float)extentY;
                        }
                        else
                        {
                            sq = (float)extentY / (float)extentX;
                        }
                        fits = extentX <= maxAtlasDimX && extentY <= maxAtlasDimY;
                    }
                    pr.Set(extentX, extentY, outW, outH, root, fits, e, sq);
                    if (LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        MB2_Log.LogDebug("Probe success efficiency w=" + extentX + " h=" + extentY + " e=" + e + " sq=" + sq + " fits=" + fits);
                    }
                    return true;
                }
            }
            Debug.LogError("Should never get here.");
            return false;
        }

        // PORTED_RVA: 0x8d1d6a8
        private bool ProbeMultiAtlas(Image[] imgsToAdd, int idealAtlasW, int idealAtlasH, float imgArea, int maxAtlasDimX, int maxAtlasDimY, ProbeResult pr)
        {
            int numAtlases = 0;
            Node root = new Node(NodeType.maxDim);
            root.r = new PixRect(0, 0, idealAtlasW, idealAtlasH);
            for (int i = 0; i < imgsToAdd.Length; i++)
            {
                if (root.Insert(imgsToAdd[i], false) == null)
                {
                    if (imgsToAdd[i].x > idealAtlasW && imgsToAdd[i].y > idealAtlasH)
                    {
                        return false;
                    }
                    Node newRoot = new Node(NodeType.Container);
                    newRoot.r = new PixRect(0, 0, root.r.w + idealAtlasW, idealAtlasH);
                    Node newAtlas = new Node(NodeType.maxDim);
                    newAtlas.r = new PixRect(root.r.w, 0, idealAtlasW, idealAtlasH);
                    newRoot.child[1] = newAtlas;
                    newRoot.child[0] = root;
                    root = newRoot;
                    root.Insert(imgsToAdd[i], false);
                    numAtlases++;
                }
            }
            pr.numAtlases = numAtlases;
            pr.root = root;
            pr.totalAtlasArea = (float)(numAtlases * maxAtlasDimX * maxAtlasDimY);
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                MB2_Log.LogDebug("Probe success efficiency numAtlases=" + numAtlases + " totalArea=" + pr.totalAtlasArea);
            }
            return true;
        }

        // PORTED_RVA: 0x8d1d598
        internal void GetExtent(Node r, ref int x, ref int y)
        {
            if (r.img != null)
            {
                if (r.r.x + r.img.w > x)
                {
                    x = r.r.x + r.img.w;
                }
                if (r.r.y + r.img.h > y)
                {
                    y = r.r.y + r.img.h;
                }
            }
            if (r.child[0] != null)
            {
                GetExtent(r.child[0], ref x, ref y);
            }
            if (r.child[1] != null)
            {
                GetExtent(r.child[1], ref x, ref y);
            }
        }

        // PORTED_RVA: 0x8d1dac8
        private int StepWidthHeight(int oldVal, int step, int maxDim)
        {
            if (atlasMustBePowerOfTwo && oldVal < maxDim)
            {
                return oldVal * 2;
            }
            int newVal = oldVal + step;
            if (newVal > maxDim && oldVal < maxDim)
            {
                newVal = maxDim;
            }
            return newVal;
        }

        // PORTED_RVA: 0x8d1daf4
        public override AtlasPackingResult[] GetRects(List<Vector2> imgWidthHeights, int maxDimensionX, int maxDimensionY, int atPadding)
        {
            List<AtlasPadding> paddings = new List<AtlasPadding>();
            for (int i = 0; i < imgWidthHeights.Count; i++)
            {
                AtlasPadding p = default;
                p.topBottom = atPadding;
                p.leftRight = atPadding;
                paddings.Add(p);
            }
            return GetRects(imgWidthHeights, paddings, maxDimensionX, maxDimensionY, false);
        }

        // PORTED_RVA: 0x8d1dc4c
        public override AtlasPackingResult[] GetRects(List<Vector2> imgWidthHeights, List<AtlasPadding> paddings, int maxDimensionX, int maxDimensionY, bool doMultiAtlas)
        {
            int maxPadX = 0;
            int maxPadY = 0;
            for (int i = 0; i < paddings.Count; i++)
            {
                maxPadX = Mathf.Max(maxPadX, paddings[i].leftRight);
                maxPadY = Mathf.Max(maxPadY, paddings[i].topBottom);
            }
            int minImageSizeX = maxPadX * 2 + 2;
            int minImageSizeY = maxPadY * 2 + 2;
            if (doMultiAtlas)
            {
                return _GetRectsMultiAtlas(imgWidthHeights, paddings, maxDimensionX, maxDimensionY, minImageSizeX, minImageSizeY, minImageSizeX, minImageSizeY);
            }
            AtlasPackingResult res = _GetRectsSingleAtlas(imgWidthHeights, paddings, maxDimensionX, maxDimensionY, minImageSizeX, minImageSizeY, minImageSizeX, minImageSizeY, 0);
            if (res == null)
            {
                return null;
            }
            return new AtlasPackingResult[] { res };
        }

        // PORTED_RVA: 0x8d1f054
        private AtlasPackingResult _GetRectsSingleAtlas(List<Vector2> imgWidthHeights, List<AtlasPadding> paddings, int maxDimensionX, int maxDimensionY, int minImageSizeX, int minImageSizeY, int masterImageSizeX, int masterImageSizeY, int recursionDepth)
        {
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                Debug.Log(string.Format("_GetRects numImages={0}, maxDimension={1}, minImageSizeX={2}, minImageSizeY={3}, masterImageSizeX={4}, masterImageSizeY={5}, recursionDepth={6}", imgWidthHeights.Count, maxDimensionX, minImageSizeX, minImageSizeY, masterImageSizeX, masterImageSizeY, recursionDepth));
            }
            if (recursionDepth > MAX_RECURSION_DEPTH && LOG_LEVEL >= MB2_LogLevel.error)
            {
                Debug.LogError("Maximum recursion depth reached. The baked atlas is likely not very good.  This happens when the packed atlases exceeds the maximum atlas size in one or both dimensions so that the atlas needs to be downscaled AND there are some very thin or very small images (only-a-few-pixels). these very thin images can 'vanish' completely when the atlas is downscaled.\n\n Try one or more of the following: using multiple atlases, increase the maximum atlas size, don't use 'force-power-of-two', remove the source materials that are are using very small/thin textures.");
            }
            float imgArea = 0f;
            int maxW = 0;
            int maxH = 0;
            Image[] imgsToAdd = new Image[imgWidthHeights.Count];
            for (int i = 0; i < imgsToAdd.Length; i++)
            {
                Image im = new Image(i, (int)imgWidthHeights[i].x, (int)imgWidthHeights[i].y, paddings[i], minImageSizeX, minImageSizeY);
                imgsToAdd[i] = im;
                maxW = Mathf.Max(maxW, im.w);
                maxH = Mathf.Max(maxH, im.h);
                imgArea += (float)(im.w * im.h);
            }
            if ((float)maxH / (float)maxW > 2f)
            {
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    MB2_Log.LogDebug("Using height Comparer");
                }
                Array.Sort(imgsToAdd, new ImageHeightComparer());
            }
            else if ((float)maxH / (float)maxW < 0.5f)
            {
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    MB2_Log.LogDebug("Using width Comparer");
                }
                Array.Sort(imgsToAdd, new ImageWidthComparer());
            }
            else
            {
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    MB2_Log.LogDebug("Using area Comparer");
                }
                Array.Sort(imgsToAdd, new ImageAreaComparer());
            }

            int sqrtArea = (int)Mathf.Sqrt(imgArea);
            int idealW;
            int idealH;
            if (atlasMustBePowerOfTwo)
            {
                idealW = idealH = RoundToNearestPositivePowerOfTwo(sqrtArea);
                if (maxW > idealW)
                {
                    idealW = CeilToNearestPowerOfTwo(idealW);
                }
                if (maxH > idealH)
                {
                    idealH = CeilToNearestPowerOfTwo(idealH);
                }
            }
            else
            {
                idealW = sqrtArea;
                idealH = sqrtArea;
                if (maxW > sqrtArea)
                {
                    idealW = maxW;
                    idealH = Mathf.Max(Mathf.CeilToInt(imgArea / (float)maxW), maxH);
                }
                if (maxH > sqrtArea)
                {
                    idealW = Mathf.Max(Mathf.CeilToInt(imgArea / (float)maxH), maxW);
                    idealH = maxH;
                }
            }
            if (idealW == 0)
            {
                idealW = 4;
            }
            if (idealH == 0)
            {
                idealH = 4;
            }
            int stepW = (int)((float)idealW * 0.15f);
            int stepH = (int)((float)idealH * 0.15f);
            if (stepW == 0)
            {
                stepW = 1;
            }
            if (stepH == 0)
            {
                stepH = 1;
            }

            int curH = idealH;
            int curW = idealW;
            int numWidthSteps = 0;
            while (curH < sqrtArea * 1000)
            {
                numWidthSteps = 0;
                curW = idealW;
                while (curW < sqrtArea * 1000)
                {
                    ProbeResult pr = new ProbeResult();
                    if (LOG_LEVEL >= MB2_LogLevel.trace)
                    {
                        Debug.Log("Probing h=" + curH + " w=" + curW);
                    }
                    if (ProbeSingleAtlas(imgsToAdd, curW, curH, imgArea, maxDimensionX, maxDimensionY, pr))
                    {
                        if (bestRoot == null)
                        {
                            bestRoot = pr;
                        }
                        else if (pr.GetScore(atlasMustBePowerOfTwo) > bestRoot.GetScore(atlasMustBePowerOfTwo))
                        {
                            bestRoot = pr;
                        }
                        break;
                    }
                    curW = StepWidthHeight(curW, stepW, maxDimensionX);
                    if (LOG_LEVEL >= MB2_LogLevel.trace)
                    {
                        MB2_Log.LogDebug("increasing Width h=" + curH + " w=" + curW);
                    }
                    numWidthSteps++;
                }
                curH = StepWidthHeight(curH, stepH, maxDimensionY);
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    MB2_Log.LogDebug("increasing Height h=" + curH + " w=" + curW);
                }
                if (numWidthSteps <= 0)
                {
                    break;
                }
            }

            if (bestRoot == null)
            {
                return null;
            }

            int outW = 0;
            int outH = 0;
            if (atlasMustBePowerOfTwo)
            {
                outW = Mathf.Min(CeilToNearestPowerOfTwo(bestRoot.w), maxDimensionX);
                outH = Mathf.Min(CeilToNearestPowerOfTwo(bestRoot.h), maxDimensionY);
                if (outH < outW / 2)
                {
                    outH = outW / 2;
                }
                if (outW < outH / 2)
                {
                    outW = outH / 2;
                }
            }
            else
            {
                outW = Mathf.Min(bestRoot.w, maxDimensionX);
                outH = Mathf.Min(bestRoot.h, maxDimensionY);
            }
            bestRoot.outW = outW;
            bestRoot.outH = outH;
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                Debug.Log("Best fit found: atlasW=" + outW + " atlasH" + outH + " w=" + bestRoot.w + " h=" + bestRoot.h + " efficiency=" + bestRoot.efficiency + " squareness=" + bestRoot.squareness + " fits in max dimension=" + bestRoot.largerOrEqualToMaxDim);
            }

            List<Image> images = new List<Image>();
            flattenTree(bestRoot.root, images);
            images.Sort(new ImgIDComparer());

            if (ScaleAtlasToFitMaxDim(new Vector2(bestRoot.w, bestRoot.h), images, maxDimensionX, maxDimensionY, paddings[0], minImageSizeX, minImageSizeY, masterImageSizeX, masterImageSizeY, ref outW, ref outH, out float padX, out float padY, out int newMinSizeX, out int newMinSizeY) && recursionDepth <= MAX_RECURSION_DEPTH)
            {
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    Debug.Log("==================== REDOING PACKING ================");
                }
                return _GetRectsSingleAtlas(imgWidthHeights, paddings, maxDimensionX, maxDimensionY, newMinSizeX, newMinSizeY, masterImageSizeX, masterImageSizeY, recursionDepth + 1);
            }

            AtlasPackingResult res = new AtlasPackingResult(paddings.ToArray());
            res.rects = new Rect[images.Count];
            res.srcImgIdxs = new int[images.Count];
            res.atlasX = outW;
            res.atlasY = outH;
            res.usedW = -1;
            res.usedH = -1;
            for (int i = 0; i < images.Count; i++)
            {
                Image im = images[i];
                Rect r = new Rect(
                    (float)im.x / (float)outW + padX,
                    (float)im.y / (float)outH + padY,
                    (float)im.w / (float)outW - padX * 2f,
                    (float)im.h / (float)outH - padY * 2f);
                res.rects[i] = r;
                res.srcImgIdxs[i] = im.imgId;
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    MB2_Log.LogDebug("Image: " + i + " imgID=" + im.imgId + " x=" + (r.x * outW) + " y=" + (r.y * outH) + " w=" + (r.width * outW) + " h=" + (r.height * outH) + " padding=" + (paddings[i].leftRight * 2) + "x" + (paddings[i].topBottom * 2));
                }
            }
            res.CalcUsedWidthAndHeight();
            return res;
        }

        // PORTED_RVA: 0x8d1de18
        private AtlasPackingResult[] _GetRectsMultiAtlas(List<Vector2> imgWidthHeights, List<AtlasPadding> paddings, int maxDimensionPassedX, int maxDimensionPassedY, int minImageSizeX, int minImageSizeY, int masterImageSizeX, int masterImageSizeY)
        {
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                Debug.Log(string.Format("_GetRects numImages={0}, maxDimensionX={1}, maxDimensionY={2} minImageSizeX={3}, minImageSizeY={4}, masterImageSizeX={5}, masterImageSizeY={6}", imgWidthHeights.Count, maxDimensionPassedX, maxDimensionPassedY, minImageSizeX, minImageSizeY, masterImageSizeX, masterImageSizeY));
            }
            int maxDimX = maxDimensionPassedX;
            int maxDimY = maxDimensionPassedY;
            Image[] imgsToAdd = new Image[imgWidthHeights.Count];
            if (atlasMustBePowerOfTwo)
            {
                maxDimX = RoundToNearestPositivePowerOfTwo(maxDimX);
                maxDimY = RoundToNearestPositivePowerOfTwo(maxDimY);
            }
            for (int i = 0; i < imgsToAdd.Length; i++)
            {
                int w = (int)imgWidthHeights[i].x;
                int h = (int)imgWidthHeights[i].y;
                w = Mathf.Min(w, maxDimX - paddings[i].leftRight * 2);
                h = Mathf.Min(h, maxDimY - paddings[i].topBottom * 2);
                imgsToAdd[i] = new Image(i, w, h, paddings[i], minImageSizeX, minImageSizeY);
            }

            int idealW = maxDimX;
            int idealH = maxDimY;
            if (atlasMustBePowerOfTwo)
            {
                idealH = RoundToNearestPositivePowerOfTwo(maxDimY);
                idealW = RoundToNearestPositivePowerOfTwo(maxDimX);
            }
            if (idealW == 0)
            {
                idealW = 4;
            }
            if (idealH == 0)
            {
                idealH = 4;
            }

            ProbeResult pr = new ProbeResult();
            Array.Sort(imgsToAdd, new ImageHeightComparer());
            if (ProbeMultiAtlas(imgsToAdd, idealW, idealH, 0f, maxDimX, maxDimY, pr))
            {
                bestRoot = pr;
            }
            Array.Sort(imgsToAdd, new ImageWidthComparer());
            if (ProbeMultiAtlas(imgsToAdd, idealW, idealH, 0f, maxDimX, maxDimY, pr) && pr.totalAtlasArea < bestRoot.totalAtlasArea)
            {
                bestRoot = pr;
            }
            Array.Sort(imgsToAdd, new ImageAreaComparer());
            if (ProbeMultiAtlas(imgsToAdd, idealW, idealH, 0f, maxDimX, maxDimY, pr) && pr.totalAtlasArea < bestRoot.totalAtlasArea)
            {
                bestRoot = pr;
            }

            if (bestRoot == null)
            {
                return null;
            }

            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                Debug.Log("Best fit found: w=" + bestRoot.w + " h=" + bestRoot.h + " efficiency=" + bestRoot.efficiency + " squareness=" + bestRoot.squareness + " fits in max dimension=" + bestRoot.largerOrEqualToMaxDim);
            }

            List<AtlasPackingResult> results = new List<AtlasPackingResult>();
            List<Node> atlasRoots = new List<Node>();
            Stack<Node> stack = new Stack<Node>();
            Node cur = bestRoot.root;
            while (cur != null)
            {
                stack.Push(cur);
                cur = cur.child[0];
            }
            while (stack.Count > 0)
            {
                Node popped = stack.Pop();
                if (popped.isFullAtlas == NodeType.maxDim)
                {
                    atlasRoots.Add(popped);
                }
                if (popped.child[1] != null)
                {
                    Node c = popped.child[1];
                    while (c != null)
                    {
                        stack.Push(c);
                        c = c.child[0];
                    }
                }
            }

            for (int i = 0; i < atlasRoots.Count; i++)
            {
                List<Image> images = new List<Image>();
                flattenTree(atlasRoots[i], images);
                Rect[] rects = new Rect[images.Count];
                int[] srcImgIdxs = new int[images.Count];
                for (int j = 0; j < images.Count; j++)
                {
                    rects[j] = new Rect(images[j].x - atlasRoots[i].r.x, images[j].y, images[j].w, images[j].h);
                    srcImgIdxs[j] = images[j].imgId;
                }
                AtlasPackingResult apr = new AtlasPackingResult(paddings.ToArray());
                GetExtent(atlasRoots[i], ref apr.usedW, ref apr.usedH);
                apr.usedW -= atlasRoots[i].r.x;
                int outW = apr.usedW;
                int outH = apr.usedH;
                if (atlasMustBePowerOfTwo)
                {
                    outW = Mathf.Min(CeilToNearestPowerOfTwo(outW), atlasRoots[i].r.w);
                    outH = Mathf.Min(CeilToNearestPowerOfTwo(outH), atlasRoots[i].r.h);
                    if (outH < outW / 2)
                    {
                        outH = outW / 2;
                    }
                    if (outW < outH / 2)
                    {
                        outW = outH / 2;
                    }
                }
                apr.atlasX = outW;
                apr.atlasY = outH;
                apr.rects = rects;
                apr.srcImgIdxs = srcImgIdxs;
                apr.CalcUsedWidthAndHeight();
                results.Add(apr);
                ConvertToRectsWithoutPaddingAndNormalize01(apr, paddings[i]);
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    MB2_Log.LogDebug(string.Format("Done GetRects "));
                }
            }
            return results.ToArray();
        }

        // PORTED_RVA: 0x8d13450
        public MB2_TexturePackerRegular()
        {
        }
    }
}
