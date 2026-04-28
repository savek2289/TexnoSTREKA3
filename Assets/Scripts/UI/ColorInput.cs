using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColorInput : MonoBehaviour
{
    [SerializeField] private GameObject celectFrame;
    [SerializeField] private GameObject celectFrame1;

    [Space(10)]

    [SerializeField] private GameObject miniBlackCelectFrame;
    [SerializeField] private GameObject miniRedCelectFrame;
    [SerializeField] private GameObject miniGreenCelectFrame;
    [SerializeField] private GameObject miniYellowCelectFrame;

    private Dictionary<string, int> celectedColors = new();

    private CelectedCelectFrame celectedFrame;
    private GameObject celectedFrameGameObj;

    private int celectFramePos = 0;
    private int celectFrame1Pos = 0;

    private bool initialized = false;

    private readonly string[] colorKeys = { "black", "red", "green", "yellow" };

    private enum CelectedCelectFrame
    {
        none,
        first,
        second
    }

    private void Start()
    {
        celectedColors.Add("black", 2);
        celectedColors.Add("red", 0);
        celectedColors.Add("green", 0);
        celectedColors.Add("yellow", 0);

        ChangeFrameView();

        initialized = true;
    }

    private void Update()
    {
        if (celectedFrame != CelectedCelectFrame.none)
        {
            celectedFrameGameObj.TryGetComponent(out RectTransform rt);

            if (rt == null) return;

            if (celectedFrame == CelectedCelectFrame.first)
            {
                if (Input.GetKeyUp(KeyCode.Q) && celectFramePos <= 3)
                {
                    rt.anchoredPosition += new Vector2(150, 0);
                    celectFramePos++;
                }
                if (celectFramePos > 3)
                {
                    rt.anchoredPosition = new Vector2(-225, 65.5f);
                    celectFramePos = 0;
                }
            }
            else if (celectedFrame == CelectedCelectFrame.second)
            {
                if (Input.GetKeyUp(KeyCode.E) && celectFrame1Pos <= 3)
                {
                    rt.anchoredPosition += new Vector2(150, 0);
                    celectFrame1Pos++;
                }
                if (celectFrame1Pos > 3)
                {
                    rt.anchoredPosition = new Vector2(-225, 65.5f);
                    celectFrame1Pos = 0;
                }
            }

            ChangeFrameView();
        }

        if (Input.GetKeyUp(KeyCode.Q) && celectedFrame != CelectedCelectFrame.first)
        {
            celectedFrame = CelectedCelectFrame.first;
            celectedFrameGameObj = celectFrame;
        }
        else if (Input.GetKeyUp(KeyCode.E) && celectedFrame != CelectedCelectFrame.second)
        {
            celectedFrame = CelectedCelectFrame.second;
            celectedFrameGameObj = celectFrame1;
        }
    }

    private void ChangeFrameView()
    {
        foreach (var key in colorKeys)
            celectedColors[key] = 0;

        if (celectFramePos == celectFrame1Pos)
        {
            celectedColors[colorKeys[celectFramePos]] = 2;

            celectFrame.SetActive(false);
            celectFrame1.SetActive(false);

            miniBlackCelectFrame.SetActive(celectFramePos == 0);
            miniRedCelectFrame.SetActive(celectFramePos == 1);
            miniGreenCelectFrame.SetActive(celectFramePos == 2);
            miniYellowCelectFrame.SetActive(celectFramePos == 3);
        }
        else
        {
            celectedColors[colorKeys[celectFramePos]] = 1;
            celectedColors[colorKeys[celectFrame1Pos]] = 1;

            celectFrame.SetActive(true);
            celectFrame1.SetActive(true);

            miniBlackCelectFrame.SetActive(false);
            miniRedCelectFrame.SetActive(false);
            miniGreenCelectFrame.SetActive(false);
            miniYellowCelectFrame.SetActive(false);
        }
    }

    public Dictionary<string, int> GetCelectedColors() => celectedColors;

    public int GetCelectedColor(string color) => celectedColors[color];

    public bool IsInitialized() => initialized;
}