using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BAStudio.DebugOverlay
{
    public class DebugIntGraph : Graphic
    {
        public TMPro.TextMeshProUGUI nameLabel;
        public Queue<int> dataPoints;
        public float graphWidth = 400f;
        public float graphHeight = 200f;
        public Color lineColor = Color.green;
        public int sampleSize;
        public virtual void Setup (string name, int sampleSize)
        {
            this.nameLabel.text = name;
            this.dataPoints = new Queue<int>(sampleSize);
            this.sampleSize = sampleSize;
        }

        public virtual void PushSamples (params int[] sample)
        {
            foreach (var s in sample)
            {
                if (dataPoints.Count == sampleSize)
                {
                    dataPoints.Dequeue();
                }
                dataPoints.Enqueue(s);
            }
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();

            if (dataPoints == null || dataPoints.Count < 2)
                return;

            var color = lineColor;
            float lineThickness = 2f;

            // Calculate spacing
            float xStep = graphWidth / (dataPoints.Count - 1);
            int maxValue = Mathf.Max(dataPoints.ToArray());
            if (maxValue == 0) maxValue = 1;


            var prev = 0;
            var step = 0;
            foreach (var data in dataPoints)
            {
                if (step == 0)
                {
                    prev = data;
                    step++;
                    continue;
                }
                float x1 = step * xStep;
                float y1 = (prev / (float)maxValue) * graphHeight;
                float x2 = (step + 1) * xStep;
                float y2 = (data / (float)maxValue) * graphHeight;

                DrawLine(vh, new Vector2(x1, y1), new Vector2(x2, y2), lineThickness);
                prev = data;
                step++;
            }
        }

        void DrawLine(VertexHelper vh, Vector2 start, Vector2 end, float thickness)
        {
            Vector2 dir = (end - start).normalized;
            Vector2 perpendicular = new Vector2(-dir.y, dir.x) * thickness / 2f;

            int vertexCount = vh.currentVertCount;

            vh.AddVert(start - perpendicular, color, Vector2.zero);
            vh.AddVert(start + perpendicular, color, Vector2.zero);
            vh.AddVert(end + perpendicular, color, Vector2.zero);
            vh.AddVert(end - perpendicular, color, Vector2.zero);

            vh.AddTriangle(vertexCount, vertexCount + 1, vertexCount + 2);
            vh.AddTriangle(vertexCount + 2, vertexCount + 3, vertexCount);
        }
    }
}

