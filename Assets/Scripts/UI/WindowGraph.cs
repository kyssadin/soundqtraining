using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class WindowGraph : MonoBehaviour
{
    [SerializeField] Sprite circleSprite;
    [SerializeField] Color circleColor;
    private RectTransform graphContainer;
    

    private void Awake()
    {
        graphContainer = transform.Find("graphContainer").GetComponent<RectTransform>();
    }

    private GameObject CreateCircle(Vector2 anchoredPosition)
    {
        GameObject gameObject = new GameObject("circle", typeof(Image));
        gameObject.transform.SetParent(graphContainer, false);

        gameObject.GetComponent<Image>().sprite = circleSprite;
        gameObject.GetComponent<Image>().color = circleColor;

        RectTransform rectTransform = gameObject.GetComponent<RectTransform>();
        rectTransform.anchoredPosition = anchoredPosition;
        rectTransform.sizeDelta = new Vector2(11, 11);
        rectTransform.anchorMin = new Vector2(0, 0);
        rectTransform.anchorMax = new Vector2(0, 0);

        return gameObject;
    }

    public void ShowGraph(List<float> valueList)
    {
        float graphHeight = graphContainer.sizeDelta.y;
        float graphWidth = graphContainer.sizeDelta.x;

        float yMin = valueList.Min();
        float yMax = valueList.Max();
        float yRange = yMax - yMin;
        if (yRange <= 0.001f) yRange = 1f;

        CreateAxes(yMin, yMax, graphWidth, valueList.Count);

        GameObject lastCircleGameObject = null;

        for (int i = 0; i < valueList.Count; i++)
        {
            float xNormalized = (valueList.Count > 1) ? (i / (float)(valueList.Count - 1)) : 0f;
            float xPosition = xNormalized * graphWidth;

            float yNormalized = (valueList[i] - yMin) / yRange;
            float yPosition = yNormalized * graphHeight;

            GameObject circleGameObject = CreateCircle(new Vector2(xPosition, yPosition));

            if (lastCircleGameObject != null)
            {
                CreateDotConnection(
                    lastCircleGameObject.GetComponent<RectTransform>().anchoredPosition,
                    circleGameObject.GetComponent<RectTransform>().anchoredPosition
                );
            }

            lastCircleGameObject = circleGameObject;
        }
    }


    private void CreateDotConnection(Vector2 dotPositionA, Vector2 dotPositionB)
    {
        GameObject gameObject = new GameObject("dotConnection", typeof(Image));
        gameObject.transform.SetParent(graphContainer, false);
        gameObject.GetComponent<Image>().color = new Color(1, 1, 1, .25f);

        RectTransform rectTransform = gameObject.GetComponent<RectTransform>();

        Vector2 dir = (dotPositionB - dotPositionA).normalized;
        float distance = Vector2.Distance(dotPositionA, dotPositionB);

        rectTransform.anchorMin = new Vector2(0, 0);
        rectTransform.anchorMax = new Vector2(0, 0);
        rectTransform.sizeDelta = new Vector2(distance, 3f);

        rectTransform.anchoredPosition = dotPositionA + dir * distance * .5f;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        if (angle < 0) angle += 360f;

        rectTransform.localEulerAngles = new Vector3(0, 0, angle);
    }

    private void CreateAxes(float yMinimum, float yMaximum, float graphWidth, int xCount)
    {
        float graphHeight = graphContainer.sizeDelta.y;

        // Y AXIS
        GameObject yAxis = new GameObject("yAxis", typeof(Image));
        yAxis.transform.SetParent(graphContainer, false);

        RectTransform yRect = yAxis.GetComponent<RectTransform>();
        yRect.anchorMin = new Vector2(0, 0);
        yRect.anchorMax = new Vector2(0, 0);
        yRect.pivot = new Vector2(0, 0);
        yRect.sizeDelta = new Vector2(3f, graphHeight);
        yRect.anchoredPosition = Vector2.zero;

        yAxis.GetComponent<Image>().color = Color.white;


        // X AXIS
        GameObject xAxis = new GameObject("xAxis", typeof(Image));
        xAxis.transform.SetParent(graphContainer, false);

        RectTransform xRect = xAxis.GetComponent<RectTransform>();
        xRect.anchorMin = new Vector2(0, 0);
        xRect.anchorMax = new Vector2(0, 0);
        xRect.pivot = new Vector2(0, 0);
        xRect.sizeDelta = new Vector2(graphWidth, 3f);
        xRect.anchoredPosition = Vector2.zero;

        xAxis.GetComponent<Image>().color = Color.white;

        // Y TICKS + VALUE LABELS
        int yTicks = 5;

        for (int i = 0; i <= yTicks; i++)
        {
            float t = i / (float)yTicks;
            float yPos = t * graphHeight;

            // TICK
            GameObject tick = new GameObject("yTick", typeof(Image));
            tick.transform.SetParent(graphContainer, false);

            RectTransform tickRect = tick.GetComponent<RectTransform>();
            tickRect.anchorMin = new Vector2(0, 0);
            tickRect.anchorMax = new Vector2(0, 0);
            tickRect.pivot = new Vector2(0, 0.5f);
            tickRect.sizeDelta = new Vector2(12f, 2f);
            tickRect.anchoredPosition = new Vector2(0f, yPos);
            tick.GetComponent<Image>().color = Color.white;

            // LABEL

            GameObject labelObj = new GameObject("yLabel", typeof(Text));
            labelObj.transform.SetParent(graphContainer, false);

            Text label = labelObj.GetComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 18;
            label.color = Color.white;
            label.alignment = TextAnchor.MiddleRight;

            float value = Mathf.Lerp(yMinimum, yMaximum, t);
            label.text = value.ToString("0");

            RectTransform labelRect = label.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0, 0);
            labelRect.anchorMax = new Vector2(0, 0);
            labelRect.pivot = new Vector2(1, 0.5f);
            labelRect.sizeDelta = new Vector2(40f, 20f);

            labelRect.anchoredPosition = new Vector2(-10f, yPos);
        }

        //
        // X TICKS
        //
        float xStep = (xCount > 1) ? graphWidth / (xCount - 1) : graphWidth;

        for (int i = 0; i < xCount; i++)
        {
            float xPos = i * xStep;

            GameObject tick = new GameObject("xTick", typeof(Image));
            tick.transform.SetParent(graphContainer, false);

            RectTransform tRect = tick.GetComponent<RectTransform>();
            tRect.anchorMin = new Vector2(0, 0);
            tRect.anchorMax = new Vector2(0, 0);
            tRect.sizeDelta = new Vector2(2f, 10f);
            tRect.anchoredPosition = new Vector2(xPos, -5f);

            tick.GetComponent<Image>().color = Color.white;
        }
    }


}
