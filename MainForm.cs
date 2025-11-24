
namespace _2048WinFormsApp
{
    public partial class MainForm : Form
    {
        private Label[,] labelsMap;

        private static Random random = new Random();
        private int mapSize;
        private int score = 0;
        private int bestResult = 0;
        private User currentUser;
        private bool isGameRunning = true;

        private int cellSize = 70;
        private int cellSpacing = 10;
        private int startX = 80;
        private int startY = 100;
        private const int probabilityForTwo = 75;
        private const int formPadding = 50;
        private readonly Dictionary<string, Color> _cellColors = new()
        {
            [""] = Color.FromArgb(220, 220, 220),
            ["2"] = Color.FromArgb(150, 255, 150),
            ["4"] = Color.FromArgb(255, 150, 255),
            ["8"] = Color.FromArgb(255, 200, 50),
            ["16"] = Color.FromArgb(100, 255, 100),
            ["32"] = Color.FromArgb(200, 100, 255),
            ["64"] = Color.FromArgb(255, 150, 0),
            ["128"] = Color.FromArgb(50, 255, 50),
            ["256"] = Color.FromArgb(180, 80, 255),
            ["512"] = Color.FromArgb(255, 120, 0),
            ["1024"] = Color.FromArgb(0, 255, 0),
            ["2048"] = Color.FromArgb(160, 60, 255)
        };

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (SelectGameSize() && GetUserName())
            {
                CalculateFormSize();
                currentAccountLabel.Text = $"{Properties.Resources.YourScore} {score}";
                RestartGame();
                return;
            }
            Close();
        }
        private void CalculateFormSize()
        {

            var gameFieldWidth = startX + mapSize * (cellSize + cellSpacing);
            var gameFieldHeight = startY + mapSize * (cellSize + cellSpacing);

            this.ClientSize = new Size(gameFieldWidth + formPadding, gameFieldHeight + formPadding);
        }

        private bool SelectGameSize()
        {
            using (var sizeForm = new SizeSelectionForm())
            {
                var result = sizeForm.ShowDialog();

                if (result == DialogResult.OK)
                {
                    mapSize = sizeForm.SelectedSize;
                    Settings.MapSize = mapSize;
                    return true;
                }
            }
            return false;
        }
        private void CalculateBestResult()
        {
            bestResult = GetBestResultForSize(mapSize);
        }
        private void ShowBestResult()
        {
            bestResultlabel.Text = bestResult.ToString();
        }
        public static int GetBestResultForSize(int mapSize)
        {
            var users = UsersResultStorage.GetAll();
            if (users == null || users.Count == 0)
                return 0;

            return users
                .Where(user => user.MapSize == mapSize)
                .Select(user => user.CurrentAccount)
                .DefaultIfEmpty(0)
                .Max();
        }
        
        private bool GetUserName()
        {
            using (var startForm = new StartForm())
            {
                var result = startForm.ShowDialog();

                if (result == DialogResult.OK)
                {
                    currentUser = new User(startForm.userName, mapSize);
                    return true;
                }
            }
            return false;
        }

        private string GetRandomNewNumber()
        {
            var randomValue = random.Next(100);
            return randomValue < probabilityForTwo ? "2" : "4";
        }

        private void GenerateNumber()
        {
            var emptyCells = GetEmptyCells();

            if (emptyCells.Count > 0)
            {
                var randomCell = emptyCells[random.Next(emptyCells.Count)];
                var newNumber = GetRandomNewNumber();
                labelsMap[randomCell.row, randomCell.col].Text = newNumber;
                SetLabelColor(labelsMap[randomCell.row, randomCell.col], newNumber);
            }
        }
        
        private void SetLabelColor(Label label, string value)
        {
            label.BackColor = _cellColors.GetValueOrDefault(value, Color.FromArgb(220, 220, 220));
        }
        private List<(int row, int col)> GetEmptyCells()
        {
            var emptyCells = new List<(int row, int col)>();

            for (var i = 0; i < mapSize; i++)
            {
                for (var j = 0; j < mapSize; j++)
                {
                    if (labelsMap[i, j].Text == string.Empty)
                    {
                        emptyCells.Add((i, j));
                    }
                }
            }

            return emptyCells;
        }

        private void InitMap()
        {
            ClearGameField();

            labelsMap = new Label[mapSize, mapSize];

            for (var i = 0; i < mapSize; i++)
            {
                for (var j = 0; j < mapSize; j++)
                {
                    var newLabel = CreateLabel(i, j);
                    Controls.Add(newLabel);
                    labelsMap[i, j] = newLabel;
                }
            }
        }
        private Label CreateLabel(int indexRow, int indexColumn)
        {
            var label = new Label();

            var x = startX + indexColumn * (cellSize + cellSpacing);
            var y = startY + indexRow * (cellSize + cellSpacing);

            label.BackColor = Color.FromArgb(220, 220, 220);
            label.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label.Location = new Point(x, y);
            label.Size = new Size(cellSize, cellSize);
            label.Text = "";
            label.TextAlign = ContentAlignment.MiddleCenter;

            return label;
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (!isGameRunning) return;

            var isMoved = false;

            switch (e.KeyCode)
            {
                case Keys.Right: isMoved = MoveCell(Direction.Right); break;
                case Keys.Left: isMoved = MoveCell(Direction.Left); break;
                case Keys.Up: isMoved = MoveCell(Direction.Up); break;
                case Keys.Down: isMoved = MoveCell(Direction.Down); break;
                default: return;
            }

            if (HasEmptyCells())
            {
                GenerateNumber();
            }

            if (isMoved)
            {
                CheckGameState();
            }
        }
        private void CheckGameState()
        {
            if (IsGameOver())
            {
                GameOver();
            }
        }
        private bool MoveCell(Direction direction)
        {
            var isMoved = false;

            for (var i = 0; i < mapSize; i++)
            {
                var line = GetLineForProcessing(direction, i);

                var processedLine = ProcessLine(line);

                isMoved |= ApplyProcessedLine(direction, i, processedLine);
            }

            return isMoved;
        }
        private List<string> GetLineForProcessing(Direction direction, int index)
        {
            var line = new List<string>();

            switch (direction)
            {
                case Direction.Left:
                    for (var j = 0; j < mapSize; j++)
                        line.Add(labelsMap[index, j].Text);
                    break;
                case Direction.Right:
                    for (var j = mapSize - 1; j >= 0; j--)
                        line.Add(labelsMap[index, j].Text);
                    break;
                case Direction.Up:
                    for (var j = 0; j < mapSize; j++)
                        line.Add(labelsMap[j, index].Text);
                    break;
                case Direction.Down:
                    for (var j = mapSize - 1; j >= 0; j--)
                        line.Add(labelsMap[j, index].Text);
                    break;
            }

            return line;
        }
        private List<string> ProcessLine(List<string> line)
        {
            var mergedCells = MergeNonEmptyCells(line);
            return AddEmptyCellsToEnd(mergedCells, mapSize);
        }
        private List<string> MergeNonEmptyCells(List<string> line)
        {
            var nonEmpty = line.Where(cell => !string.IsNullOrEmpty(cell)).ToList();
            var merged = new List<string>();

            for (var i = 0; i < nonEmpty.Count; i++)
            {
                if (i < nonEmpty.Count - 1 && nonEmpty[i] == nonEmpty[i + 1])
                {
                    var mergedValue = int.Parse(nonEmpty[i]) * 2;
                    merged.Add(mergedValue.ToString());
                    score += mergedValue;
                    currentUser.CurrentAccount = score;
                    UpdateScoreDisplay();
                    i++;
                }
                else
                {
                    merged.Add(nonEmpty[i]);
                }
            }
            return merged;
        }
        private List<string> AddEmptyCellsToEnd(List<string> cells, int mapSize)
        {
            var result = new List<string>(cells);

            while (result.Count < mapSize)
            {
                result.Add(string.Empty);
            }

            return result;
        }


        private bool ApplyProcessedLine(Direction direction, int index, List<string> processedLine)
        {
            var isMoved = false;

            switch (direction)
            {
                case Direction.Left:
                    for (var j = 0; j < mapSize; j++)
                    {
                        if (labelsMap[index, j].Text != processedLine[j])
                        {
                            labelsMap[index, j].Text = processedLine[j];
                            SetLabelColor(labelsMap[index, j], processedLine[j]);
                            isMoved = true;
                        }
                    }
                    break;

                case Direction.Right:
                    for (var j = 0; j < mapSize; j++)
                    {
                        var actualPos = mapSize - 1 - j;
                        if (labelsMap[index, actualPos].Text != processedLine[j])
                        {
                            labelsMap[index, actualPos].Text = processedLine[j];
                            SetLabelColor(labelsMap[index, actualPos], processedLine[j]);
                            isMoved = true;
                        }
                    }
                    break;

                case Direction.Up:
                    for (var j = 0; j < mapSize; j++)
                    {
                        if (labelsMap[j, index].Text != processedLine[j])
                        {
                            labelsMap[j, index].Text = processedLine[j];
                            SetLabelColor(labelsMap[j, index], processedLine[j]);
                            isMoved = true;
                        }
                    }
                    break;

                case Direction.Down:
                    for (var j = 0; j < mapSize; j++)
                    {
                        var actualPos = mapSize - 1 - j;
                        if (labelsMap[actualPos, index].Text != processedLine[j])
                        {
                            labelsMap[actualPos, index].Text = processedLine[j];
                            SetLabelColor(labelsMap[actualPos, index], processedLine[j]);
                            isMoved = true;
                        }
                    }
                    break;
            }

            return isMoved;
        }
        private void GameOver()
        {
            isGameRunning = false;
            try
            {
                currentUser.MapSize = mapSize;
                UsersResultStorage.Add(currentUser);
                CalculateBestResult();
                ShowBestResult();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения результата: {ex.Message}");
            }

            var message = $"{Properties.Resources.GameOver} {currentUser.Name}, {Properties.Resources.YourScore} {score}";
            MessageBox.Show(message, Properties.Resources.GameOver);
        }
        private bool IsGameOver()
        {
            return !HasEmptyCells() && !CanMakeMove();
        }
        private void RestartGame()
        {
            ClearGameField();
            score = 0;
            isGameRunning = true;
            UpdateScoreDisplay();

            InitMap();
            GenerateNumber();
            CalculateBestResult();
            ShowBestResult();

        }
        private void ClearGameField()
        {
            if (labelsMap != null)
            {
                var oldRows = labelsMap.GetLength(0);
                var oldColumns = labelsMap.GetLength(1);

                for (var i = 0; i < oldRows; i++)
                {
                    for (var j = 0; j < oldColumns; j++)
                    {
                        if (labelsMap[i, j] != null)
                        {
                            if (Controls.Contains(labelsMap[i, j]))
                            {
                                Controls.Remove(labelsMap[i, j]);
                            }
                            labelsMap[i, j].Dispose();
                        }
                    }
                }
                labelsMap = null;
            }
        }
        private bool HasEmptyCells()
        {
            return GetEmptyCells().Count > 0;
        }
        private bool CanMakeMove()
        {
            if (HasEmptyCells())
                return true;

            for (var i = 0; i < mapSize; i++)
            {
                for (var j = 0; j < mapSize; j++)
                {
                    var current = labelsMap[i, j].Text;
                    if (string.IsNullOrEmpty(current)) continue;

                    if (j < mapSize - 1 && current == labelsMap[i, j + 1].Text)
                        return true;

                    if (i < mapSize - 1 && current == labelsMap[i + 1, j].Text)
                        return true;
                }
            }

            return false;
        }

        private void UpdateScoreDisplay()
        {
            currentAccountLabel.Text = $"{Properties.Resources.YourScore} {score}";

            if (currentUser != null)
            {
                currentUser.CurrentAccount = score;
            }
        }

        private void StartOverToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RestartGame();
        }

        private void ExitGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ShowRules()
        {
            using var rulesForm = new RulesForm();
            var result = rulesForm.ShowDialog();
        }

        private void viewRulesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowRules();
        }

        private void viewResultsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var userResultForm = new UsersResultForm();
            userResultForm.SetMapSize(mapSize);
            var result = userResultForm.ShowDialog();
        }

        private void changeSizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (SelectGameSize())
            {
                if (currentUser != null)
                {
                    currentUser.MapSize = mapSize;
                }

                CalculateFormSize();
                RestartGame();
            }
        }
    }
}
