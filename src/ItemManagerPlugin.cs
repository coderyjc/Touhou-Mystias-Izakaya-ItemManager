using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using GameData.Core.Collections.DaySceneUtility.Collections;
using GameData.RunTime.Common;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;

namespace TouhouMystiaIzakaya.ItemManagerMod
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public sealed class ItemManagerPlugin : BasePlugin
    {
        public const string PluginGuid = "local.touhoumystiaizakaya.itemmanager";
        public const string PluginName = "Item Manager";
        public const string PluginVersion = "0.3.0";

        internal static ManualLogSource Logger;

        public override void Load()
        {
            Logger = Log;
            AddComponent<ItemManagerBehaviour>();
            Log.LogInfo("Item Manager loaded. Press F1 in game to open the window.");
        }
    }

    public sealed class ItemManagerBehaviour : MonoBehaviour
    {
        private const int MaxVisibleRows = 300;

        private static readonly CategoryInfo[] Categories = new CategoryInfo[]
        {
            new CategoryInfo("食材", Product.ProductType.Ingredient),
            new CategoryInfo("道具", Product.ProductType.Item),
            new CategoryInfo("食谱", Product.ProductType.Recipe),
            new CategoryInfo("厨具", Product.ProductType.Cooker),
            new CategoryInfo("料理", Product.ProductType.Food),
            new CategoryInfo("酒水", Product.ProductType.Beverage),
            new CategoryInfo("徽章", Product.ProductType.Badge),
            new CategoryInfo("金钱", Product.ProductType.Money)
        };

        private const string DefaultCsv =
            "# Item Manager static table. UTF-8 CSV: category,type,id,name,source\r\n" +
            "金钱,Money,0,金钱,core\r\n";

        private readonly List<ItemEntry> _allEntries = new List<ItemEntry>();
        private readonly List<ItemEntry> _entries = new List<ItemEntry>();
        private readonly HashSet<string> _enabledSources = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private Rect _windowRect = new Rect(80f, 80f, 760f, 700f);
        private Vector2 _scroll;
        private bool _visible;
        private bool _loadedStaticData;
        private int _categoryIndex;
        private int _quantity = 1;
        private string _quantityText = "1";
        private string _manualIdText = "0";
        private string _searchText = string.Empty;
        private string _statusText = "按 F1 打开物品管理器。";
        private string _csvPath;
        private string _enabledSourceText = "core";
        private int _hiddenSourceEntries;
        private GUI.WindowFunction _windowFunction;

        public ItemManagerBehaviour(IntPtr pointer)
            : base(pointer)
        {
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F1))
            {
                _visible = !_visible;
                if (_visible && !_loadedStaticData)
                {
                    LoadStaticEntries();
                }
            }
        }

        private void OnGUI()
        {
            if (!_visible)
            {
                return;
            }

            GUI.depth = -1000;
            if (_windowFunction == null)
            {
                _windowFunction = DelegateSupport.ConvertDelegate<GUI.WindowFunction>(new Action<int>(DrawWindow));
            }

            _windowRect = GUI.Window(0x5197, _windowRect, _windowFunction, "东方夜雀食堂 - 物品管理器");
        }

        private void DrawWindow(int windowId)
        {
            try
            {
                if (!_loadedStaticData)
                {
                    LoadStaticEntries();
                }

                DrawToolbar();
                DrawControls();

                GUILayout.Space(8f);
                GUILayout.Label(_statusText);
                GUILayout.Space(4f);
                DrawEntries();
            }
            catch (Exception ex)
            {
                _statusText = "错误: " + ex.Message;
                if (ItemManagerPlugin.Logger != null)
                {
                    ItemManagerPlugin.Logger.LogError(ex);
                }
            }

            GUI.DragWindow(new Rect(0f, 0f, 10000f, 24f));
        }

        private void DrawToolbar()
        {
            GUILayout.BeginHorizontal();
            for (int i = 0; i < Categories.Length; i++)
            {
                bool selected = i == _categoryIndex;
                if (GUILayout.Toggle(selected, Categories[i].Label, GUI.skin.button, GUILayout.Height(28f)))
                {
                    if (_categoryIndex != i)
                    {
                        _categoryIndex = i;
                        ApplyCategoryFilter();
                    }
                }
            }
            GUILayout.EndHorizontal();
        }

        private void DrawControls()
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label("搜索", GUILayout.Width(42f));
            string nextSearch = GUILayout.TextField(_searchText, GUILayout.Width(190f));
            if (nextSearch != _searchText)
            {
                _searchText = nextSearch;
                _scroll = Vector2.zero;
            }

            GUILayout.Label("ID", GUILayout.Width(22f));
            _manualIdText = GUILayout.TextField(_manualIdText, GUILayout.Width(82f));

            GUILayout.Label("数量", GUILayout.Width(36f));
            string nextQty = GUILayout.TextField(_quantityText, GUILayout.Width(78f));
            if (nextQty != _quantityText)
            {
                _quantityText = nextQty;
                ParseQuantity();
            }

            if (GUILayout.Button("获取ID", GUILayout.Width(72f)))
            {
                GiveManualId();
            }
            if (GUILayout.Button("重读表", GUILayout.Width(72f)))
            {
                LoadStaticEntries();
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("-10", GUILayout.Width(44f)))
            {
                SetQuantity(_quantity - 10);
            }
            if (GUILayout.Button("-1", GUILayout.Width(38f)))
            {
                SetQuantity(_quantity - 1);
            }
            if (GUILayout.Button("+1", GUILayout.Width(38f)))
            {
                SetQuantity(_quantity + 1);
            }
            if (GUILayout.Button("+10", GUILayout.Width(44f)))
            {
                SetQuantity(_quantity + 10);
            }
            GUILayout.EndHorizontal();
        }

        private void DrawEntries()
        {
            if (_entries.Count == 0)
            {
                GUILayout.Label("这个分类在静态表中暂无条目，可手输 ID 后点“获取ID”。");
                return;
            }

            string needle = (_searchText ?? string.Empty).Trim();
            GUILayout.BeginHorizontal();
            GUILayout.Label("ID", GUILayout.Width(58f));
            GUILayout.Label("名称", GUILayout.Width(340f));
            GUILayout.Label("来源", GUILayout.Width(70f));
            GUILayout.Label("状态", GUILayout.Width(90f));
            GUILayout.Label("操作", GUILayout.Width(80f));
            GUILayout.EndHorizontal();

            int shown = 0;
            int matched = 0;
            _scroll = GUILayout.BeginScrollView(_scroll, GUILayout.Height(540f));
            for (int i = 0; i < _entries.Count; i++)
            {
                ItemEntry entry = _entries[i];
                if (!MatchesSearch(entry, needle))
                {
                    continue;
                }

                matched++;
                if (shown >= MaxVisibleRows)
                {
                    continue;
                }

                shown++;
                GUILayout.BeginHorizontal();
                GUILayout.Label(entry.Id.ToString(), GUILayout.Width(58f));
                GUILayout.Label(entry.Name, GUILayout.Width(340f));
                GUILayout.Label(entry.Source, GUILayout.Width(70f));
                GUILayout.Label(entry.StatusText, GUILayout.Width(90f));
                if (GUILayout.Button("获取", GUILayout.Width(80f)))
                {
                    Give(entry);
                }
                GUILayout.EndHorizontal();
            }
            GUILayout.EndScrollView();

            if (matched > MaxVisibleRows)
            {
                GUILayout.Label("已显示 " + MaxVisibleRows + " / " + matched + " 条，请用搜索缩小范围。");
            }
        }

        [HideFromIl2Cpp]
        private bool MatchesSearch(ItemEntry entry, string needle)
        {
            if (string.IsNullOrEmpty(needle))
            {
                return true;
            }

            return entry.Id.ToString().IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0
                || entry.Name.IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0
                || entry.Category.IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0
                || entry.Source.IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void ParseQuantity()
        {
            int parsed;
            if (!int.TryParse(_quantityText, out parsed))
            {
                parsed = 1;
            }

            SetQuantity(parsed);
        }

        private void SetQuantity(int value)
        {
            if (value < 1)
            {
                value = 1;
            }
            if (value > 999999)
            {
                value = 999999;
            }

            _quantity = value;
            _quantityText = value.ToString();
        }

        [HideFromIl2Cpp]
        private void LoadStaticEntries()
        {
            _loadedStaticData = true;
            _allEntries.Clear();

            try
            {
                EnsureStaticFileExists();
                RefreshEnabledSources();
                string[] lines = File.ReadAllLines(_csvPath, Encoding.UTF8);
                int skipped = 0;
                _hiddenSourceEntries = 0;

                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    string trimmed = line.Trim();
                    if (trimmed.StartsWith("#", StringComparison.Ordinal))
                    {
                        continue;
                    }
                    if (trimmed.StartsWith("category,", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    List<string> fields = ParseCsvLine(line);
                    if (fields.Count < 4)
                    {
                        skipped++;
                        continue;
                    }

                    Product.ProductType type;
                    if (!TryParseProductType(fields[1], out type))
                    {
                        skipped++;
                        continue;
                    }

                    int id;
                    if (!int.TryParse((fields[2] ?? string.Empty).Trim(), out id))
                    {
                        skipped++;
                        continue;
                    }

                    string category = CleanField(fields[0]);
                    string name = CleanField(fields[3]);
                    string source = fields.Count >= 5 ? NormalizeSource(fields[4]) : "core";
                    if (string.IsNullOrEmpty(category))
                    {
                        category = GetCategoryLabel(type);
                    }
                    if (string.IsNullOrEmpty(name))
                    {
                        name = category + " #" + id;
                    }
                    if (!IsSourceEnabled(source))
                    {
                        _hiddenSourceEntries++;
                        continue;
                    }

                    _allEntries.Add(new ItemEntry(type, id, name, category, source, string.Empty));
                }

                EnsureMoneyEntry();
                ApplyCategoryFilter();
                if (skipped > 0)
                {
                    _statusText = _statusText + " 跳过 " + skipped + " 行。";
                }
                if (_hiddenSourceEntries > 0)
                {
                    _statusText = _statusText + " 隐藏未启用 DLC 条目 " + _hiddenSourceEntries + " 条。";
                }
            }
            catch (Exception ex)
            {
                _statusText = "读取静态表失败: " + ex.Message;
                if (ItemManagerPlugin.Logger != null)
                {
                    ItemManagerPlugin.Logger.LogError(ex);
                }
            }
        }

        [HideFromIl2Cpp]
        private void ApplyCategoryFilter()
        {
            _entries.Clear();
            _scroll = Vector2.zero;

            Product.ProductType type = GetCurrentProductType();
            for (int i = 0; i < _allEntries.Count; i++)
            {
                ItemEntry entry = _allEntries[i];
                if (entry.Type == type)
                {
                    _entries.Add(entry);
                }
            }

            _statusText = Categories[_categoryIndex].Label + ": " + _entries.Count + " 条静态条目。启用来源: " + _enabledSourceText + "。";
            if (_hiddenSourceEntries > 0)
            {
                _statusText = _statusText + " 隐藏未启用 DLC 条目 " + _hiddenSourceEntries + " 条。";
            }
        }

        [HideFromIl2Cpp]
        private void EnsureStaticFileExists()
        {
            if (string.IsNullOrEmpty(_csvPath))
            {
                _csvPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BepInEx", "config", "ItemManager", "items.csv");
            }

            string directory = Path.GetDirectoryName(_csvPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (!File.Exists(_csvPath))
            {
                File.WriteAllText(_csvPath, DefaultCsv, new UTF8Encoding(true));
            }
        }

        [HideFromIl2Cpp]
        private void EnsureMoneyEntry()
        {
            for (int i = 0; i < _allEntries.Count; i++)
            {
                if (_allEntries[i].Type == Product.ProductType.Money)
                {
                    return;
                }
            }

            _allEntries.Add(new ItemEntry(Product.ProductType.Money, 0, "金钱", "金钱", "core", string.Empty));
        }

        [HideFromIl2Cpp]
        private List<string> ParseCsvLine(string line)
        {
            List<string> fields = new List<string>();
            StringBuilder field = new StringBuilder();
            bool quoted = false;

            for (int i = 0; i < line.Length; i++)
            {
                char ch = line[i];
                if (ch == '"')
                {
                    if (quoted && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        quoted = !quoted;
                    }
                }
                else if (ch == ',' && !quoted)
                {
                    fields.Add(field.ToString());
                    field.Length = 0;
                }
                else
                {
                    field.Append(ch);
                }
            }

            fields.Add(field.ToString());
            return fields;
        }

        [HideFromIl2Cpp]
        private string CleanField(string value)
        {
            if (value == null)
            {
                return string.Empty;
            }

            return value.Trim();
        }

        [HideFromIl2Cpp]
        private void RefreshEnabledSources()
        {
            _enabledSources.Clear();
            _enabledSources.Add("core");
            _enabledSources.Add("manual");

            bool hasSteamDlcConfig;
            bool unlockAll;
            HashSet<string> appIds = ReadSteamDlcConfig(out hasSteamDlcConfig, out unlockAll);

            AddDlcSourceIfEnabled("dlc1", "1838750", hasSteamDlcConfig, unlockAll, appIds);
            AddDlcSourceIfEnabled("dlc2", "1927110", hasSteamDlcConfig, unlockAll, appIds);
            AddDlcSourceIfEnabled("dlc3", "2191950", hasSteamDlcConfig, unlockAll, appIds);
            AddDlcSourceIfEnabled("dlc4", "2399330", hasSteamDlcConfig, unlockAll, appIds);
            AddDlcSourceIfEnabled("dlc5", "2399331", hasSteamDlcConfig, unlockAll, appIds);
            AddDlcSourceIfEnabled("dlcmusic", "2122050", hasSteamDlcConfig, unlockAll, appIds);

            _enabledSourceText = BuildEnabledSourceText();
        }

        [HideFromIl2Cpp]
        private void AddDlcSourceIfEnabled(string source, string appId, bool hasSteamDlcConfig, bool unlockAll, HashSet<string> appIds)
        {
            if (!HasBundlePrefix(source))
            {
                return;
            }

            if (!hasSteamDlcConfig || unlockAll || appIds.Contains(appId))
            {
                _enabledSources.Add(source);
            }
        }

        [HideFromIl2Cpp]
        private bool HasBundlePrefix(string source)
        {
            try
            {
                string bundleDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Touhou Mystia Izakaya_Data", "StreamingAssets", "aa", "StandaloneWindows64");
                if (!Directory.Exists(bundleDir))
                {
                    return false;
                }

                string prefix = source + "_";
                string[] files = Directory.GetFiles(bundleDir, prefix + "*", SearchOption.TopDirectoryOnly);
                return files.Length > 0;
            }
            catch
            {
                return false;
            }
        }

        [HideFromIl2Cpp]
        private HashSet<string> ReadSteamDlcConfig(out bool hasSteamDlcConfig, out bool unlockAll)
        {
            HashSet<string> appIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            hasSteamDlcConfig = false;
            unlockAll = true;

            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "steam_settings", "configs.app.ini");
                if (!File.Exists(path))
                {
                    return appIds;
                }

                hasSteamDlcConfig = true;
                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = (lines[i] ?? string.Empty).Trim();
                    if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal) || line.StartsWith(";", StringComparison.Ordinal) || line.StartsWith("[", StringComparison.Ordinal))
                    {
                        continue;
                    }

                    int equalsIndex = line.IndexOf("=", StringComparison.Ordinal);
                    if (equalsIndex <= 0)
                    {
                        continue;
                    }

                    string key = line.Substring(0, equalsIndex).Trim();
                    string value = line.Substring(equalsIndex + 1).Trim();
                    if (key.Equals("unlock_all", StringComparison.OrdinalIgnoreCase))
                    {
                        unlockAll = value != "0" && !value.Equals("false", StringComparison.OrdinalIgnoreCase);
                    }
                    else if (IsDigitsOnly(key))
                    {
                        appIds.Add(key);
                    }
                }
            }
            catch (Exception ex)
            {
                hasSteamDlcConfig = false;
                unlockAll = true;
                if (ItemManagerPlugin.Logger != null)
                {
                    ItemManagerPlugin.Logger.LogWarning("Failed to read steam DLC config: " + ex.Message);
                }
            }

            return appIds;
        }

        [HideFromIl2Cpp]
        private bool IsDigitsOnly(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            for (int i = 0; i < value.Length; i++)
            {
                if (value[i] < '0' || value[i] > '9')
                {
                    return false;
                }
            }

            return true;
        }

        [HideFromIl2Cpp]
        private string NormalizeSource(string value)
        {
            string source = CleanField(value).ToLowerInvariant();
            if (string.IsNullOrEmpty(source))
            {
                return "core";
            }

            return source;
        }

        [HideFromIl2Cpp]
        private bool IsSourceEnabled(string source)
        {
            return _enabledSources.Contains(NormalizeSource(source));
        }

        [HideFromIl2Cpp]
        private string BuildEnabledSourceText()
        {
            string[] order = new string[] { "core", "dlc1", "dlc2", "dlc3", "dlc4", "dlc5", "dlcmusic" };
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < order.Length; i++)
            {
                if (!_enabledSources.Contains(order[i]))
                {
                    continue;
                }

                if (builder.Length > 0)
                {
                    builder.Append(", ");
                }
                builder.Append(order[i]);
            }

            if (builder.Length == 0)
            {
                return "core";
            }

            return builder.ToString();
        }

        [HideFromIl2Cpp]
        private Product.ProductType GetCurrentProductType()
        {
            return Categories[_categoryIndex].Type;
        }

        [HideFromIl2Cpp]
        private string GetCategoryLabel(Product.ProductType type)
        {
            for (int i = 0; i < Categories.Length; i++)
            {
                if (Categories[i].Type == type)
                {
                    return Categories[i].Label;
                }
            }

            return type.ToString();
        }

        [HideFromIl2Cpp]
        private bool TryParseProductType(string value, out Product.ProductType type)
        {
            string key = (value ?? string.Empty).Trim().ToLowerInvariant();
            if (key == "ingredient" || key == "ingredients" || key == "食材")
            {
                type = Product.ProductType.Ingredient;
                return true;
            }
            if (key == "item" || key == "items" || key == "道具" || key == "物品")
            {
                type = Product.ProductType.Item;
                return true;
            }
            if (key == "recipe" || key == "recipes" || key == "食谱")
            {
                type = Product.ProductType.Recipe;
                return true;
            }
            if (key == "cooker" || key == "cookers" || key == "厨具")
            {
                type = Product.ProductType.Cooker;
                return true;
            }
            if (key == "food" || key == "foods" || key == "料理" || key == "菜品")
            {
                type = Product.ProductType.Food;
                return true;
            }
            if (key == "beverage" || key == "beverages" || key == "drink" || key == "drinks" || key == "酒水")
            {
                type = Product.ProductType.Beverage;
                return true;
            }
            if (key == "badge" || key == "badges" || key == "徽章")
            {
                type = Product.ProductType.Badge;
                return true;
            }
            if (key == "money" || key == "金钱" || key == "钱")
            {
                type = Product.ProductType.Money;
                return true;
            }

            type = Product.ProductType.Item;
            return false;
        }

        [HideFromIl2Cpp]
        private void GiveManualId()
        {
            int id;
            if (!int.TryParse((_manualIdText ?? string.Empty).Trim(), out id))
            {
                _statusText = "ID 无效。";
                return;
            }

            Product.ProductType type = GetCurrentProductType();
            ItemEntry entry = FindEntry(type, id);
            if (entry == null)
            {
                string category = Categories[_categoryIndex].Label;
                entry = new ItemEntry(type, id, category + " #" + id, category, "manual", string.Empty);
                _entries.Insert(0, entry);
            }

            Give(entry);
        }

        [HideFromIl2Cpp]
        private ItemEntry FindEntry(Product.ProductType type, int id)
        {
            for (int i = 0; i < _allEntries.Count; i++)
            {
                ItemEntry entry = _allEntries[i];
                if (entry.Type == type && entry.Id == id)
                {
                    return entry;
                }
            }

            return null;
        }

        [HideFromIl2Cpp]
        private void Give(ItemEntry entry)
        {
            try
            {
                Product product = new Product(entry.Type, entry.Id, _quantity, entry.Name);
                RunTimeStorage.SendToStorage(product, false);
                entry.StatusText = "已加 +" + _quantity;
                _statusText = "已添加 " + _quantity + " x " + entry.Name + "。";
                if (ItemManagerPlugin.Logger != null)
                {
                    ItemManagerPlugin.Logger.LogInfo(_statusText);
                }
            }
            catch (Exception ex)
            {
                _statusText = "添加失败: " + ex.Message;
                if (ItemManagerPlugin.Logger != null)
                {
                    ItemManagerPlugin.Logger.LogError(ex);
                }
            }
        }
    }

    internal sealed class CategoryInfo
    {
        public readonly string Label;
        public readonly Product.ProductType Type;

        public CategoryInfo(string label, Product.ProductType type)
        {
            Label = label;
            Type = type;
        }
    }

    internal sealed class ItemEntry
    {
        public readonly Product.ProductType Type;
        public readonly int Id;
        public readonly string Name;
        public readonly string Category;
        public readonly string Source;
        public string StatusText;

        public ItemEntry(Product.ProductType type, int id, string name, string category, string source, string statusText)
        {
            Type = type;
            Id = id;
            Name = name;
            Category = category;
            Source = source;
            StatusText = statusText;
        }
    }
}
