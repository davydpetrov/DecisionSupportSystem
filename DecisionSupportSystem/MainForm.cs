using System;
using System.Data;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace DecisionSupportSystem
{
    public partial class MainForm : Form
    {
        private DatabaseHelper dbHelper;

        // Елементи Лаби 1
        private DataGridView dgvAlternatives, dgvCriteria, dgvLPR, dgvVectors;
        private TextBox txtAltName, txtCritName, txtLPRName, txtLPRRange, txtVectorMark;
        private ComboBox cbVectorAlt, cbVectorCrit;

        // Елементи Лаби 2
        private TabPage tabPareto;
        private Label lblParetoPair, lblParetoResult;
        private ComboBox cbParetoLPR;
        private Button btnParetoA, btnParetoB, btnParetoEq, btnParetoCannot, btnSaveRanks;
        private DataGridView dgvCompareDetails, dgvAdjacencyMatrix, dgvFinalRanking, dgvDbResults;
        private List<Tuple<int, string>> currentAlternatives;
        private int[,] adjacencyMatrix;
        private int currentI = 0, currentJ = 1;

        // Елементи Лаби 3
        private TabPage tabCollective;
        private DataGridView dgvVotingProfile, dgvPairwise;
        private Button btnCalculateCollective;
        private Label lblCondorcet, lblSimpson;

        // Елементи Лаби 4 (Матричні ігри)
        private TabPage tabGame;
        private DataGridView dgvGameMatrix;
        private Button btnPlayA1, btnPlayA2, btnCalculateMaximin;
        private Label lblGameStory, lblGameResult, lblScore, lblMaximinResult;
        private int playerScore = 0;
        private Random rnd = new Random();

        public MainForm()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            this.Text = "Система підтримки прийняття рішень (Лаби 1, 2, 3, 4)";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterScreen;

            BuildUI();
            RefreshAllData();
        }

        private string ShowInputDialog(string text, string caption, string defaultValue = "")
        {
            Form prompt = new Form() { Width = 400, Height = 180, FormBorderStyle = FormBorderStyle.FixedDialog, Text = caption, StartPosition = FormStartPosition.CenterScreen, MaximizeBox = false, MinimizeBox = false };
            Label textLabel = new Label() { Left = 20, Top = 20, Width = 340, Text = text };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 340, Text = defaultValue };
            Button confirmation = new Button() { Text = "Зберегти", Left = 260, Top = 90, Width = 100, DialogResult = DialogResult.OK };
            prompt.Controls.Add(textLabel); prompt.Controls.Add(textBox); prompt.Controls.Add(confirmation);
            prompt.AcceptButton = confirmation;
            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text.Trim() : null;
        }

        private void BuildUI()
        {
            TabControl tabs = new TabControl { Dock = DockStyle.Fill };

            // Вкладка 1: Альтернативи
            TabPage tabAlt = new TabPage("Альтернативи");
            dgvAlternatives = new DataGridView { Left = 10, Top = 10, Width = 550, Height = 500, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false };
            txtAltName = new TextBox { Left = 580, Top = 30, Width = 280 };
            Button btnAddAlt = new Button { Text = "Додати", Left = 580, Top = 60, Width = 280 };
            Button btnDelAlt = new Button { Text = "Видалити", Left = 580, Top = 100, Width = 280 };
            Button btnEditAlt = new Button { Text = "Редагувати обрану", Left = 580, Top = 140, Width = 280, BackColor = Color.LightGoldenrodYellow };
            btnAddAlt.Click += (s, e) => { if (!string.IsNullOrWhiteSpace(txtAltName.Text)) { dbHelper.AddAlternative(txtAltName.Text); txtAltName.Clear(); RefreshAllData(); } };
            btnDelAlt.Click += (s, e) => DeleteRow(dgvAlternatives, dbHelper.DeleteAlternative);
            btnEditAlt.Click += (s, e) => {
                if (dgvAlternatives.SelectedRows.Count == 0) return;
                int id = Convert.ToInt32(dgvAlternatives.SelectedRows[0].Cells["ID"].Value);
                string oldName = dgvAlternatives.SelectedRows[0].Cells["Назва альтернативи"].Value.ToString();
                string newName = ShowInputDialog("Нова назва:", "Редагування", oldName);
                if (!string.IsNullOrEmpty(newName) && newName != oldName) { dbHelper.UpdateAlternative(id, newName); RefreshAllData(); }
            };
            tabAlt.Controls.AddRange(new Control[] { dgvAlternatives, new Label { Text = "Назва альтернативи:", Left = 580, Top = 10 }, txtAltName, btnAddAlt, btnDelAlt, btnEditAlt });

            // Вкладка 2: Критерії
            TabPage tabCrit = new TabPage("Критерії");
            dgvCriteria = new DataGridView { Left = 10, Top = 10, Width = 550, Height = 500, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false };
            txtCritName = new TextBox { Left = 580, Top = 30, Width = 280 };
            Button btnAddCrit = new Button { Text = "Додати", Left = 580, Top = 60, Width = 280 };
            Button btnDelCrit = new Button { Text = "Видалити", Left = 580, Top = 100, Width = 280 };
            Button btnEditCrit = new Button { Text = "Редагувати обраний", Left = 580, Top = 140, Width = 280, BackColor = Color.LightGoldenrodYellow };
            btnAddCrit.Click += (s, e) => { if (!string.IsNullOrWhiteSpace(txtCritName.Text)) { dbHelper.AddCriterion(txtCritName.Text); txtCritName.Clear(); RefreshAllData(); } };
            btnDelCrit.Click += (s, e) => DeleteRow(dgvCriteria, dbHelper.DeleteCriterion);
            btnEditCrit.Click += (s, e) => {
                if (dgvCriteria.SelectedRows.Count == 0) return;
                int id = Convert.ToInt32(dgvCriteria.SelectedRows[0].Cells["ID"].Value);
                string oldName = dgvCriteria.SelectedRows[0].Cells["Назва критерію"].Value.ToString();
                string newName = ShowInputDialog("Нова назва:", "Редагування", oldName);
                if (!string.IsNullOrEmpty(newName) && newName != oldName) { dbHelper.UpdateCriterion(id, newName); RefreshAllData(); }
            };
            tabCrit.Controls.AddRange(new Control[] { dgvCriteria, new Label { Text = "Назва критерію:", Left = 580, Top = 10 }, txtCritName, btnAddCrit, btnDelCrit, btnEditCrit });

            // Вкладка 3: Експерти
            TabPage tabLPR = new TabPage("Експерти");
            dgvLPR = new DataGridView { Left = 10, Top = 10, Width = 550, Height = 500, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false };
            txtLPRName = new TextBox { Left = 580, Top = 30, Width = 280 };
            txtLPRRange = new TextBox { Left = 580, Top = 80, Width = 280 };
            Button btnAddLPR = new Button { Text = "Додати", Left = 580, Top = 110, Width = 280 };
            Button btnDelLPR = new Button { Text = "Видалити", Left = 580, Top = 150, Width = 280 };
            btnAddLPR.Click += (s, e) => { if (int.TryParse(txtLPRRange.Text, out int range) && !string.IsNullOrWhiteSpace(txtLPRName.Text)) { dbHelper.AddLPR(txtLPRName.Text, range); txtLPRName.Clear(); txtLPRRange.Clear(); RefreshAllData(); } };
            btnDelLPR.Click += (s, e) => DeleteRow(dgvLPR, dbHelper.DeleteLPR);
            tabLPR.Controls.AddRange(new Control[] { dgvLPR, new Label { Text = "Ім'я:", Left = 580, Top = 10 }, txtLPRName, new Label { Text = "Ранг:", Left = 580, Top = 60 }, txtLPRRange, btnAddLPR, btnDelLPR });

            // Вкладка 4: Оцінки
            TabPage tabVect = new TabPage("Оцінки");
            dgvVectors = new DataGridView { Left = 10, Top = 10, Width = 550, Height = 500, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AllowUserToAddRows = false };
            cbVectorAlt = new ComboBox { Left = 580, Top = 30, Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
            cbVectorCrit = new ComboBox { Left = 580, Top = 80, Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
            txtVectorMark = new TextBox { Left = 580, Top = 130, Width = 280 };
            Button btnAddVect = new Button { Text = "Оцінити", Left = 580, Top = 160, Width = 280 };
            Button btnDelVect = new Button { Text = "Видалити", Left = 580, Top = 200, Width = 280 };
            btnAddVect.Click += (s, e) => { if (cbVectorAlt.SelectedValue != null && cbVectorCrit.SelectedValue != null && !string.IsNullOrWhiteSpace(txtVectorMark.Text)) { dbHelper.AddVector((int)cbVectorAlt.SelectedValue, (int)cbVectorCrit.SelectedValue, txtVectorMark.Text); txtVectorMark.Clear(); RefreshAllData(); } };
            btnDelVect.Click += (s, e) => DeleteRow(dgvVectors, dbHelper.DeleteVector);
            tabVect.Controls.AddRange(new Control[] { dgvVectors, new Label { Text = "Альтернатива:", Left = 580, Top = 10 }, cbVectorAlt, new Label { Text = "Критерій:", Left = 580, Top = 60 }, cbVectorCrit, new Label { Text = "Оцінка:", Left = 580, Top = 110 }, txtVectorMark, btnAddVect, btnDelVect });

            tabs.TabPages.AddRange(new TabPage[] { tabAlt, tabCrit, tabLPR, tabVect });
            BuildParetoUI(tabs);
            BuildCollectiveUI(tabs);
            BuildGameUI(tabs); // ДОДАЄМО 4 ЛАБУ
            this.Controls.Add(tabs);
        }

        private void RefreshAllData()
        {
            try
            {
                DataTable alts = dbHelper.GetAlternatives(); DataTable crits = dbHelper.GetCriteria(); DataTable lprs = dbHelper.GetLPRs();
                dgvAlternatives.DataSource = alts; dgvCriteria.DataSource = crits; dgvLPR.DataSource = lprs; dgvVectors.DataSource = dbHelper.GetVectors();
                cbVectorAlt.DataSource = alts; cbVectorAlt.DisplayMember = "Назва альтернативи"; cbVectorAlt.ValueMember = "ID";
                cbVectorCrit.DataSource = crits; cbVectorCrit.DisplayMember = "Назва критерію"; cbVectorCrit.ValueMember = "ID";
                cbParetoLPR.DataSource = lprs; cbParetoLPR.DisplayMember = "Ім`я експерта"; cbParetoLPR.ValueMember = "ID";
                dgvDbResults.DataSource = dbHelper.GetDbResults();
            }
            catch { }
        }

        private void DeleteRow(DataGridView grid, Action<int> deleteMethod) { if (grid.SelectedRows.Count > 0) { int id = Convert.ToInt32(grid.SelectedRows[0].Cells["ID"].Value); if (MessageBox.Show("Точно видалити?", "Увага", MessageBoxButtons.YesNo) == DialogResult.Yes) { deleteMethod(id); RefreshAllData(); } } }

        // ======================================================================
        //                     ЛАБА 2 (ПАРЕТО)
        // ======================================================================
        private void BuildParetoUI(TabControl tabs)
        {
            tabPareto = new TabPage("ПР (Вар. 9)");
            cbParetoLPR = new ComboBox { Left = 20, Top = 25, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            Button btnStartPareto = new Button { Text = "Почати", Left = 210, Top = 24, Width = 100 };
            lblParetoPair = new Label { Left = 20, Top = 65, Width = 450, Height = 40, Font = new Font("Arial", 10, FontStyle.Bold) };
            dgvCompareDetails = new DataGridView { Left = 20, Top = 110, Width = 450, Height = 140, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false };
            btnParetoA = new Button { Text = "1. Краща", Left = 20, Top = 265, Width = 105, Height = 35 }; btnParetoB = new Button { Text = "2. Краща", Left = 130, Top = 265, Width = 105, Height = 35 }; btnParetoEq = new Button { Text = "Еквівалентні", Left = 240, Top = 265, Width = 105, Height = 35 }; btnParetoCannot = new Button { Text = "Не можу", Left = 350, Top = 265, Width = 120, Height = 35 };
            dgvAdjacencyMatrix = new DataGridView { Left = 20, Top = 315, Width = 450, Height = 230, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            lblParetoResult = new Label { Left = 500, Top = 25, Width = 450, Height = 40, Font = new Font("Arial", 9, FontStyle.Italic), ForeColor = Color.Blue };
            dgvFinalRanking = new DataGridView { Left = 500, Top = 70, Width = 450, Height = 180, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false };
            btnSaveRanks = new Button { Text = "Зберегти ранги", Left = 500, Top = 265, Width = 450, Height = 35, BackColor = Color.LightGreen };
            dgvDbResults = new DataGridView { Left = 500, Top = 315, Width = 450, Height = 230, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

            btnStartPareto.Click += StartParetoSurvey; btnParetoA.Click += (s, e) => RegisterPairResult(1); btnParetoB.Click += (s, e) => RegisterPairResult(2); btnParetoEq.Click += (s, e) => RegisterPairResult(0); btnParetoCannot.Click += (s, e) => RegisterPairResult(0); btnSaveRanks.Click += SaveRanksToDb;
            tabPareto.Controls.AddRange(new Control[] { cbParetoLPR, btnStartPareto, lblParetoPair, dgvCompareDetails, btnParetoA, btnParetoB, btnParetoEq, btnParetoCannot, dgvAdjacencyMatrix, lblParetoResult, dgvFinalRanking, btnSaveRanks, dgvDbResults });
            tabs.TabPages.Add(tabPareto); btnParetoA.Enabled = false; btnParetoB.Enabled = false; btnParetoEq.Enabled = false; btnParetoCannot.Enabled = false;
        }
        private void StartParetoSurvey(object sender, EventArgs e) { if (cbParetoLPR.SelectedValue == null) return; DataTable dt = dbHelper.GetAlternatives(); currentAlternatives = new List<Tuple<int, string>>(); foreach (DataRow row in dt.Rows) currentAlternatives.Add(new Tuple<int, string>(Convert.ToInt32(row["ID"]), row["Назва альтернативи"].ToString())); if (currentAlternatives.Count < 2) return; adjacencyMatrix = new int[currentAlternatives.Count, currentAlternatives.Count]; currentI = 0; currentJ = 1; btnParetoA.Enabled = true; btnParetoB.Enabled = true; btnParetoEq.Enabled = true; btnParetoCannot.Enabled = true; ShowNextPair(); }
        private void ShowNextPair() { var alt1 = currentAlternatives[currentI]; var alt2 = currentAlternatives[currentJ]; lblParetoPair.Text = $"1. {alt1.Item2}   VS   2. {alt2.Item2}"; dgvCompareDetails.DataSource = dbHelper.GetComparisonSpecs(alt1.Item1, alt2.Item1); }
        private void RegisterPairResult(int result) { if (result == 1) adjacencyMatrix[currentI, currentJ] = 1; else if (result == 2) adjacencyMatrix[currentJ, currentI] = 1; currentJ++; if (currentJ >= currentAlternatives.Count) { currentI++; currentJ = currentI + 1; } if (currentI < currentAlternatives.Count - 1) ShowNextPair(); else { lblParetoPair.Text = "Опитування завершено!"; btnParetoA.Enabled = false; btnParetoB.Enabled = false; btnParetoEq.Enabled = false; btnParetoCannot.Enabled = false; DisplayAdjacencyMatrix(); FindParetoOptimal(); } }
        private void DisplayAdjacencyMatrix() { int n = currentAlternatives.Count; dgvAdjacencyMatrix.Columns.Clear(); dgvAdjacencyMatrix.Columns.Add("Alt", "Alt"); for (int i = 0; i < n; i++) dgvAdjacencyMatrix.Columns.Add($"Col{i}", $"A{i + 1}"); for (int i = 0; i < n; i++) { var row = new DataGridViewRow(); row.CreateCells(dgvAdjacencyMatrix); row.Cells[0].Value = $"A{i + 1}"; for (int j = 0; j < n; j++) row.Cells[j + 1].Value = adjacencyMatrix[i, j]; dgvAdjacencyMatrix.Rows.Add(row); } }
        private void FindParetoOptimal() { int n = currentAlternatives.Count; List<string> optimalAlts = new List<string>(); for (int j = 0; j < n; j++) { bool isOptimal = true; for (int i = 0; i < n; i++) { if (adjacencyMatrix[i, j] == 1) { isOptimal = false; break; } } if (isOptimal) optimalAlts.Add($"A{j + 1}"); } lblParetoResult.Text = "Парето: " + string.Join(", ", optimalAlts); dgvFinalRanking.Columns.Clear(); dgvFinalRanking.Columns.Add("ID", "ID"); dgvFinalRanking.Columns["ID"].Visible = false; dgvFinalRanking.Columns.Add("Name", "Альтернатива"); dgvFinalRanking.Columns.Add("Range", "Ранг"); for (int i = 0; i < n; i++) dgvFinalRanking.Rows.Add(currentAlternatives[i].Item1, $"A{i + 1}: {currentAlternatives[i].Item2}", optimalAlts.Contains($"A{i + 1}") ? "1" : ""); }
        private void SaveRanksToDb(object sender, EventArgs e) { if (dgvFinalRanking.Rows.Count == 0) return; int lprId = (int)cbParetoLPR.SelectedValue; int n = dgvFinalRanking.Rows.Count; HashSet<int> checkStrict = new HashSet<int>(); Dictionary<int, int> dataToSave = new Dictionary<int, int>(); for (int i = 0; i < n; i++) { var cellVal = dgvFinalRanking.Rows[i].Cells["Range"].Value; if (cellVal == null || !int.TryParse(cellVal.ToString(), out int r) || r < 1 || r > n) return; if (checkStrict.Contains(r)) return; checkStrict.Add(r); dataToSave[Convert.ToInt32(dgvFinalRanking.Rows[i].Cells["ID"].Value)] = r; } foreach (var pair in dataToSave) dbHelper.SaveResult(lprId, pair.Key, pair.Value); dgvDbResults.DataSource = dbHelper.GetDbResults(); }

        // ======================================================================
        //                     ЛАБА 3 (КОЛЕКТИВНЕ ПР)
        // ======================================================================
        private void BuildCollectiveUI(TabControl tabs)
        {
            tabCollective = new TabPage("Колективне ПР");
            btnCalculateCollective = new Button { Text = "Розрахувати", Left = 20, Top = 20, Width = 400, Height = 40 };
            dgvVotingProfile = new DataGridView { Left = 20, Top = 90, Width = 930, Height = 150, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false };
            dgvPairwise = new DataGridView { Left = 20, Top = 280, Width = 500, Height = 250, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false };
            lblCondorcet = new Label { Left = 540, Top = 280, Width = 400, Height = 60, Font = new Font("Arial", 11, FontStyle.Bold) };
            lblSimpson = new Label { Left = 540, Top = 350, Width = 400, Height = 100, Font = new Font("Arial", 11, FontStyle.Bold) };
            btnCalculateCollective.Click += ExecuteCollectiveDecision;
            tabCollective.Controls.AddRange(new Control[] { btnCalculateCollective, dgvVotingProfile, dgvPairwise, lblCondorcet, lblSimpson });
            tabs.TabPages.Add(tabCollective);
        }
        private void ExecuteCollectiveDecision(object sender, EventArgs e)
        {
            DataTable rawData = dbHelper.GetAllResults(); if (rawData.Rows.Count == 0) return;
            var experts = rawData.AsEnumerable().Select(r => new { Id = r.Field<int>("LPR_id"), Name = r.Field<string>("LPR_name") }).Distinct().ToList(); var alts = rawData.AsEnumerable().Select(r => new { Id = r.Field<int>("Alternative_id"), Name = r.Field<string>("Alternative_name") }).Distinct().OrderBy(a => a.Id).ToList();
            dgvVotingProfile.Columns.Clear(); dgvVotingProfile.Columns.Add("Rank", "Ранг"); foreach (var exp in experts) dgvVotingProfile.Columns.Add($"Exp_{exp.Id}", exp.Name);
            int n = alts.Count; for (int rank = 1; rank <= n; rank++) { var row = new DataGridViewRow(); row.CreateCells(dgvVotingProfile); row.Cells[0].Value = rank.ToString(); int colIdx = 1; foreach (var exp in experts) { var altData = rawData.AsEnumerable().FirstOrDefault(r => r.Field<int>("LPR_id") == exp.Id && r.Field<int>("Alternative_range") == rank); row.Cells[colIdx++].Value = altData != null ? altData.Field<string>("Alternative_name") : "-"; } dgvVotingProfile.Rows.Add(row); }
            int[,] pairwise = new int[n, n]; for (int i = 0; i < n; i++) { for (int j = 0; j < n; j++) { if (i == j) continue; int iBeatsJ = 0; foreach (var exp in experts) { var rankI = rawData.AsEnumerable().FirstOrDefault(r => r.Field<int>("LPR_id") == exp.Id && r.Field<int>("Alternative_id") == alts[i].Id)?.Field<int>("Alternative_range") ?? 999; var rankJ = rawData.AsEnumerable().FirstOrDefault(r => r.Field<int>("LPR_id") == exp.Id && r.Field<int>("Alternative_id") == alts[j].Id)?.Field<int>("Alternative_range") ?? 999; if (rankI < rankJ) iBeatsJ++; } pairwise[i, j] = iBeatsJ; } }
            dgvPairwise.Columns.Clear(); dgvPairwise.Columns.Add("Alt", "Alt"); for (int i = 0; i < n; i++) dgvPairwise.Columns.Add($"C_{i}", $"A{i + 1}"); for (int i = 0; i < n; i++) { var row = new DataGridViewRow(); row.CreateCells(dgvPairwise); row.Cells[0].Value = $"A{i + 1}: {alts[i].Name}"; for (int j = 0; j < n; j++) row.Cells[j + 1].Value = i == j ? "-" : pairwise[i, j].ToString(); dgvPairwise.Rows.Add(row); }
            string condorcetWinner = "Немає"; for (int i = 0; i < n; i++) { bool isCondorcet = true; for (int j = 0; j < n; j++) { if (i != j && pairwise[i, j] <= pairwise[j, i]) { isCondorcet = false; break; } } if (isCondorcet) { condorcetWinner = alts[i].Name; break; } }
            lblCondorcet.Text = $"КОНДОРСЕ: {condorcetWinner}";
            int maxMinScore = -1; List<string> simpsonWinners = new List<string>(); for (int i = 0; i < n; i++) { int minScoreForI = 999; for (int j = 0; j < n; j++) { if (i != j && pairwise[i, j] < minScoreForI) minScoreForI = pairwise[i, j]; } if (minScoreForI > maxMinScore) { maxMinScore = minScoreForI; simpsonWinners.Clear(); simpsonWinners.Add(alts[i].Name); } else if (minScoreForI == maxMinScore) simpsonWinners.Add(alts[i].Name); }
            lblSimpson.Text = $"СІМПСОН: {string.Join(", ", simpsonWinners)}\n(Мінімум голосів: {maxMinScore})";
        }

        // ======================================================================
        //                     ЛАБА 4 (МАТРИЧНІ ІГРИ - МОНОПОЛІЯ)
        // ======================================================================
        private void BuildGameUI(TabControl tabs)
        {
            tabGame = new TabPage("Гра: Монополія (Лаба 4)");

            lblGameStory = new Label
            {
                Text = "СИТУАЦІЯ: Ви стали на вільну ділянку в 'Монополії'.\nВаші дії: A1 - Купити за номіналом, A2 - Відмовитись (відправити на аукціон).\nДії суперника: B1 - Агресивні торги, B2 - Пасивність.\nВи можете змінювати виграші в таблиці перед ходом!",
                Left = 20,
                Top = 20,
                Width = 600,
                Height = 70,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            // Матриця 2х2 (РЕДАГОВАНА КОРИСТУВАЧЕМ)
            dgvGameMatrix = new DataGridView { Left = 20, Top = 100, Width = 500, Height = 100, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false };
            dgvGameMatrix.Columns.Add("Str", "Ваша Стратегія"); dgvGameMatrix.Columns[0].ReadOnly = true;
            dgvGameMatrix.Columns.Add("B1", "Суперник: Агресія (B1)");
            dgvGameMatrix.Columns.Add("B2", "Суперник: Пасивність (B2)");

            // Дефолтні виграші
            dgvGameMatrix.Rows.Add("A1: Купити", "50", "50");
            dgvGameMatrix.Rows.Add("A2: Аукціон", "-100", "150");

            btnPlayA1 = new Button { Text = "Зробити хід: Купити (A1)", Left = 20, Top = 220, Width = 240, Height = 40, BackColor = Color.LightGreen };
            btnPlayA2 = new Button { Text = "Зробити хід: Аукціон (A2)", Left = 280, Top = 220, Width = 240, Height = 40, BackColor = Color.LightCoral };

            lblGameResult = new Label { Text = "Очікування ходу...", Left = 20, Top = 280, Width = 500, Height = 60, Font = new Font("Arial", 11, FontStyle.Italic) };
            lblScore = new Label { Text = "Рахунок: 0", Left = 550, Top = 100, Width = 200, Height = 40, Font = new Font("Arial", 14, FontStyle.Bold), ForeColor = Color.DarkRed };

            btnCalculateMaximin = new Button { Text = "Розрахувати Максимін (Найкраща безпечна)", Left = 20, Top = 360, Width = 500, Height = 40, BackColor = Color.LightSkyBlue, Font = new Font("Arial", 10, FontStyle.Bold) };
            lblMaximinResult = new Label { Text = "", Left = 20, Top = 420, Width = 500, Height = 60, Font = new Font("Arial", 11, FontStyle.Bold), ForeColor = Color.DarkBlue };

            btnPlayA1.Click += (s, e) => PlayGame(0);
            btnPlayA2.Click += (s, e) => PlayGame(1);
            btnCalculateMaximin.Click += CalculateMaximin;

            tabGame.Controls.AddRange(new Control[] { lblGameStory, dgvGameMatrix, btnPlayA1, btnPlayA2, lblGameResult, lblScore, btnCalculateMaximin, lblMaximinResult });
            tabs.TabPages.Add(tabGame);
        }

        private void PlayGame(int playerMoveIndex)
        {
            // Отримуємо актуальні дані з таблиці (захист від крашу)
            if (!int.TryParse(dgvGameMatrix.Rows[playerMoveIndex].Cells[1].Value?.ToString(), out int p0_b1) ||
                !int.TryParse(dgvGameMatrix.Rows[playerMoveIndex].Cells[2].Value?.ToString(), out int p0_b2))
            {
                MessageBox.Show("Помилка: В матриці мають бути тільки числа!"); return;
            }

            // Хід суперника (рандом 0 або 1)
            int opponentMove = rnd.Next(0, 2);

            // Визначаємо виграш
            int roundPayoff = opponentMove == 0 ? p0_b1 : p0_b2;
            playerScore += roundPayoff;

            string opponentAction = opponentMove == 0 ? "Агресивно торгувався (B1)" : "Спасував (B2)";
            string playerAction = playerMoveIndex == 0 ? "Купили за номіналом" : "Пішли на аукціон";

            lblGameResult.Text = $"Ви: {playerAction}.\nСуперник: {opponentAction}.\nВаш виграш у цьому раунді: {roundPayoff}!";
            lblScore.Text = $"Рахунок: {playerScore}";

            // Підсвітка обраної клітинки в матриці
            dgvGameMatrix.ClearSelection();
            dgvGameMatrix.Rows[playerMoveIndex].Cells[opponentMove + 1].Selected = true;
        }

        private void CalculateMaximin(object sender, EventArgs e)
        {
            try
            {
                int a1_b1 = int.Parse(dgvGameMatrix.Rows[0].Cells[1].Value.ToString());
                int a1_b2 = int.Parse(dgvGameMatrix.Rows[0].Cells[2].Value.ToString());
                int a2_b1 = int.Parse(dgvGameMatrix.Rows[1].Cells[1].Value.ToString());
                int a2_b2 = int.Parse(dgvGameMatrix.Rows[1].Cells[2].Value.ToString());

                // Шукаємо мінімуми в кожному рядку
                int minA1 = Math.Min(a1_b1, a1_b2);
                int minA2 = Math.Min(a2_b1, a2_b2);

                // Максимін
                int maximin = Math.Max(minA1, minA2);

                string bestStrategy = maximin == minA1 ? "A1 (Купити за номіналом)" : "A2 (Відправити на аукціон)";

                lblMaximinResult.Text = $"Мінімум для A1: {minA1}. Мінімум для A2: {minA2}.\nМАКСИМІН = {maximin}.\nГарантовано оптимальна стратегія: {bestStrategy}.";
            }
            catch
            {
                MessageBox.Show("Матриця заповнена некоректно! Введіть цілі числа.");
            }
        }
    }
}