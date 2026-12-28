using Godot;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

public partial class Main : Control
{
    private Board board;
    private minimaxBot minimaxBot;
    private NNBot nnBot;
    private NNBot nnBot2;
    private CellView[,] cellView;
    private PackedScene cellScene;
    private GridContainer grid;
    private ColorRect colorIndicator;
    private RichTextLabel searchStats;
    private int sizeX;
    private int sizeY;
    private bool locked;
    private List<Cell[,]> pendingExplosions = new List<Cell[,]>();

    public override void _Ready()
    {
        cellScene = ResourceLoader.Load<PackedScene>("res://CellView.tscn");
        grid = GetNode<GridContainer>("Cells");
        colorIndicator = GetNode<ColorRect>("colorToMoveIndicator");
        searchStats = GetNode<RichTextLabel>("SearchStats");
        board = new Board();
        minimaxBot = new minimaxBot(board, 500, 50);
        board.GetExplosions += GetExplosions;
        Instantiate1v1();
    }

    public void Instantiate1v1()
    {
        InstantiateBoard(7, 7);
        board.Start1v1();
        // Der nnBot braucht Informationen darüber wie groß das Spielfeld ist, darum erst hier initialisieren
        string json = FileAccess.GetFileAsString("res://neuralNet.json");
        NeuralNet neuralNet = JsonSerializer.Deserialize<NeuralNet>(json, NeuralNet.options);
        nnBot = new NNBot(board, neuralNet);
        json = FileAccess.GetFileAsString("res://neuralNetGen1.json");
        neuralNet = JsonSerializer.Deserialize<NeuralNet>(json, NeuralNet.options);
        nnBot2 = new NNBot(board, neuralNet);
        UpdateView();
    }

    public void Instantiate1v1v1v1()
    {
        InstantiateBoard(7, 7);
        board.Start1v1v1v1();
        // Der nnBot braucht Informationen darüber wie groß das Spielfeld ist, darum erst hier initialisieren
        string json = FileAccess.GetFileAsString("res://neuralNet.json");
        NeuralNet neuralNet = JsonSerializer.Deserialize<NeuralNet>(json);
        nnBot = new NNBot(board, neuralNet);
        UpdateView();
    }

    public void InstantiateBoard(int sizeX, int sizeY)
    {
        this.sizeX = sizeX;
        this.sizeY = sizeY;
        grid.Columns = sizeY;
        board.StartGame(sizeX, sizeY);
        cellView = new CellView[sizeX, sizeY];
        for (int y = 0; y < sizeY; y++)
        {
            for (int x = 0; x < sizeX; x++)
            {
                var cell = cellScene.Instantiate<CellView>();
                cellView[x, y] = cell;
                cell.coordinates = new Vector2I(x, y);
                cell.cellClicked += OnCellClicked;
                grid.AddChild(cell);
            }
        }
    }

    public void UpdateView()
    {
        UpdateCells(board.Cells);
        switch (board.ColorToMove)
        {
            case Color.Blue:
                colorIndicator.Color = Colors.RoyalBlue;
                break;
            case Color.Red:
                colorIndicator.Color = new Godot.Color("#D95D5D");
                break;
            case Color.Green:
                colorIndicator.Color = Colors.SeaGreen;
                break;
            case Color.Yellow:
                colorIndicator.Color = Colors.Gold;
                break;
        }

        if (board.CheckWin() != Color.None)
        {
            GD.Print(board.CheckWin() + " wins!");
        }
    }

    private void UpdateCells(Cell[,] cells)
    {
        for (int y = 0; y < sizeY; y++)
        {
            for (int x = 0; x < sizeX; x++)
            {
                cellView[x, y].UpdateCellView(cells[x, y]);
            }
        }
    }

    private void GetExplosions(List<Cell[,]> boards)
    {
        pendingExplosions = boards;
    }

    private async Task AnimateExplosions()
    {
        for (int i = 0; i < pendingExplosions.Count; i++)
        {
            UpdateCells(pendingExplosions[i]);
            if (i != pendingExplosions.Count - 1) await Task.Delay(1000);
        }

        pendingExplosions.Clear();
        return;
    }

    private async void OnCellClicked(Vector2I position)
    {
        if (locked == false)
        {
            if (board.MakeMove(position, true) == false)
            {
                GD.PrintErr("Ungültiger Zug");
                return;
            }

            locked = true;
            await AnimateExplosions();
            UpdateView();
            locked = false;
        }
        else
        {
            GD.PrintErr("Eingaben sind gelockt");
        }
    }

    public void MakeBotMove()
    {
        Vector2I move = minimaxBot.CalculateMove();
        OnCellClicked(move);
        searchStats.Text = $"""
                            Tiefe: {minimaxBot.lastDepth}
                            Bewertung: {minimaxBot.lastEvaluation}
                            """;
    }

    public void MakeNNBotMove()
    {
        Vector2I move = nnBot.CalculateMove();
        OnCellClicked(move);
        searchStats.Text = $"""
                            Bewertung: {nnBot.lastEvaluation}
                            """;
    }

    public void MakeNNBotMove2()
    {
        Vector2I move = nnBot2.CalculateMove();
        OnCellClicked(move);
        searchStats.Text = $"""
                            Bewertung: {nnBot2.lastEvaluation}
                            """;
    }
}

enum Player
{
    Human,
    MinimaxBot,
    NNBot
}