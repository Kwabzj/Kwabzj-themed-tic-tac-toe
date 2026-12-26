using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Builds the screen and handles turns. The rules are in Board.cs.</summary>
public class TicTacToeGame : MonoBehaviour
{
    private static readonly Color Background = new Color32(20, 17, 11, 255);
    private static readonly Color Gold = new Color32(242, 183, 5, 255);
    private static readonly Color Cream = new Color32(247, 236, 208, 255);
    private static readonly Color Green = new Color32(11, 93, 59, 255);

    private readonly Board board = new Board();
    private readonly Button[] squares = new Button[9];
    private readonly RawImage[] marks = new RawImage[9];

    private Texture2D star, pod;
    private Font font;
    private Text status, modeLabel;
    private char player;
    private bool againstComputer = true;

    /// <summary>Starts the game by itself, so nothing has to be set up in the scene.</summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void StartGame()
    {
        new GameObject("Tic-Tac-Toe").AddComponent<TicTacToeGame>();
    }

    private void Start()
    {
        star = Resources.Load<Texture2D>("star");
        pod = Resources.Load<Texture2D>("pod");
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        BuildScreen();
        Restart();
    }

    // ---------- Playing ----------

    private bool IsComputerTurn => againstComputer && player == 'O';

    private void Restart()
    {
        StopAllCoroutines();
        board.Reset();
        player = 'X';
        Draw();
    }

    private void ChangeMode()
    {
        againstComputer = !againstComputer;
        Restart();
    }

    private void MakeMove(int position)
    {
        if (!board.MakeMove(position, player)) return;

        if (board.WinningLine() == null && !board.IsDraw())
        {
            player = player == 'X' ? 'O' : 'X';
            if (IsComputerTurn) StartCoroutine(ComputerMove());
        }
        Draw();
    }

    private IEnumerator ComputerMove()
    {
        yield return new WaitForSeconds(0.5f);
        List<int> moves = board.AvailableMoves();
        MakeMove(moves[UnityEngine.Random.Range(0, moves.Count)]);
    }

    private void Draw()
    {
        int[] line = board.WinningLine();
        for (int i = 0; i < squares.Length; i++)
        {
            char mark = board[i];
            marks[i].enabled = mark != Board.Empty;
            marks[i].texture = mark == 'X' ? star : pod;
            squares[i].interactable = mark == Board.Empty && line == null && !IsComputerTurn;
            bool won = line != null && Array.IndexOf(line, i) >= 0;
            squares[i].image.color = won ? Cream : Green;
        }

        string name = player == 'X' ? "Gold Star" : "Cocoa Pod";
        if (line != null) status.text = name + " wins!";
        else if (board.IsDraw()) status.text = "It's a draw!";
        else status.text = name + "'s turn";

        modeLabel.text = againstComputer ? "Mode: Against the computer" : "Mode: Two players";
    }

    // ---------- Building the screen ----------

    private void BuildScreen()
    {
        if (Camera.main == null)
        {
            var cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
        }
        Camera.main.clearFlags = CameraClearFlags.SolidColor;
        Camera.main.backgroundColor = Background;

        var canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(700, 1000);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        Transform canvas = canvasObject.transform;

        var events = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        events.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
        events.AddComponent<StandaloneInputModule>();
#endif

        AddText(canvas, "Gold Coast Tic-Tac-Toe", 50, Gold, 430);
        AddText(canvas, "Gold stars vs cocoa pods", 28, Cream, 375);
        modeLabel = AddButton(canvas, new Vector2(0, 310), new Vector2(460, 60), ChangeMode);
        status = AddText(canvas, "", 40, Cream, 235);

        for (int i = 0; i < squares.Length; i++)
        {
            int position = i;
            var place = new Vector2((i % 3 - 1) * 190, 95 - (i / 3) * 190);
            Image image = AddBox(canvas, "Square " + (i + 1), place, new Vector2(178, 178), Green);
            squares[i] = image.gameObject.AddComponent<Button>();
            squares[i].transition = Selectable.Transition.None;
            squares[i].onClick.AddListener(() => MakeMove(position));

            marks[i] = new GameObject("Mark", typeof(RawImage)).GetComponent<RawImage>();
            marks[i].raycastTarget = false;
            Place(marks[i].rectTransform, image.transform, Vector2.zero, new Vector2(130, 130));
        }

        AddButton(canvas, new Vector2(0, -435), new Vector2(220, 64), Restart).text = "Restart";
    }

    private static void Place(RectTransform rect, Transform parent, Vector2 position, Vector2 size)
    {
        rect.SetParent(parent, false);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static Image AddBox(Transform parent, string name, Vector2 position, Vector2 size, Color color)
    {
        var image = new GameObject(name, typeof(Image)).GetComponent<Image>();
        image.color = color;
        Place(image.rectTransform, parent, position, size);
        return image;
    }

    private Text AddText(Transform parent, string words, int size, Color color, float y)
    {
        var text = new GameObject("Text", typeof(Text)).GetComponent<Text>();
        text.font = font;
        text.text = words;
        text.fontSize = size;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;
        Place(text.rectTransform, parent, new Vector2(0, y), new Vector2(680, 70));
        return text;
    }

    private Text AddButton(Transform parent, Vector2 position, Vector2 size, UnityEngine.Events.UnityAction action)
    {
        Image box = AddBox(parent, "Button", position, size, Gold);
        var button = box.gameObject.AddComponent<Button>();
        button.onClick.AddListener(action);
        return AddText(box.transform, "", 28, Background, 0);
    }
}
