using System.IO;
using UnityEditor;
using UnityEngine;

namespace ExcelToJson
{
    public class ExcelToJsonEditorWindow : EditorWindow
    {
        private string _excelFolderPath = "Assets/Res/Excel";
        private string _jsonOutputPath = "Assets/Res/Json";
        private Vector2 _scrollPos;
        private string _logMessages = "";

        [MenuItem("Tools/Excel To Json 转换工具")]
        public static void ShowWindow()
        {
            var window = GetWindow<ExcelToJsonEditorWindow>("Excel → JSON");
            window.minSize = new Vector2(450, 350);
        }

        private void OnGUI()
        {
            GUILayout.Space(10);

            // ========== 标题 ==========
            var titleStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                fontSize = 16,
                alignment = TextAnchor.MiddleCenter
            };
            GUILayout.Label("Excel → JSON 转换工具", titleStyle);

            GUILayout.Space(15);

            // ========== 路径设置 ==========
            EditorGUILayout.BeginVertical("box");
            GUILayout.Label("路径设置", EditorStyles.boldLabel);
            GUILayout.Space(5);

            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Excel 文件夹:", GUILayout.Width(100));
            _excelFolderPath = EditorGUILayout.TextField(_excelFolderPath);
            if (GUILayout.Button("浏览", GUILayout.Width(50)))
            {
                string selected = EditorUtility.OpenFolderPanel("选择 Excel 文件夹", Application.dataPath, "");
                if (!string.IsNullOrEmpty(selected))
                {
                    _excelFolderPath = "Assets" + selected.Replace(Application.dataPath, "");
                }
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("JSON 输出路径:", GUILayout.Width(100));
            _jsonOutputPath = EditorGUILayout.TextField(_jsonOutputPath);
            if (GUILayout.Button("浏览", GUILayout.Width(50)))
            {
                string selected = EditorUtility.OpenFolderPanel("选择 JSON 输出文件夹", Application.dataPath, "");
                if (!string.IsNullOrEmpty(selected))
                {
                    _jsonOutputPath = "Assets" + selected.Replace(Application.dataPath, "");
                }
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndVertical();

            GUILayout.Space(10);

            // ========== 操作按钮 ==========
            EditorGUILayout.BeginHorizontal();

            GUI.backgroundColor = new Color(0.3f, 0.8f, 0.3f);
            if (GUILayout.Button("转换所有 Excel 文件", GUILayout.Height(35)))
            {
                ConvertAllExcelFiles();
            }

            GUI.backgroundColor = new Color(0.3f, 0.6f, 1.0f);
            if (GUILayout.Button("转换选中的 Excel 文件", GUILayout.Height(35)))
            {
                ConvertSelectedExcelFiles();
            }

            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndHorizontal();

            GUILayout.Space(5);

            if (GUILayout.Button("清空日志", GUILayout.Height(25)))
            {
                _logMessages = "";
            }

            GUILayout.Space(5);

            // ========== 日志输出 ==========
            GUILayout.Label("转换日志:", EditorStyles.boldLabel);
            _scrollPos = EditorGUILayout.BeginScrollView(_scrollPos, "box", GUILayout.ExpandHeight(true));
            GUILayout.Label(_logMessages, EditorStyles.wordWrappedLabel);
            EditorGUILayout.EndScrollView();
        }

        /// <summary>
        /// 转换文件夹下所有 .xlsx 文件
        /// </summary>
        private void ConvertAllExcelFiles()
        {
            string fullExcelPath = Path.Combine(
                Directory.GetCurrentDirectory(), _excelFolderPath);

            if (!Directory.Exists(fullExcelPath))
            {
                Log($"❌ Excel 文件夹不存在: {_excelFolderPath}");
                Directory.CreateDirectory(fullExcelPath);
                Log($"📁 已自动创建文件夹: {_excelFolderPath}");
                return;
            }

            string[] excelFiles = Directory.GetFiles(fullExcelPath, "*.xlsx", SearchOption.AllDirectories);

            if (excelFiles.Length == 0)
            {
                Log("⚠️ 未找到任何 .xlsx 文件。");
                return;
            }

            // 过滤 Excel 临时文件（以 ~$ 开头）
            var validFiles = new System.Collections.Generic.List<string>();
            foreach (var file in excelFiles)
            {
                if (!Path.GetFileName(file).StartsWith("~$"))
                    validFiles.Add(file);
            }

            Log($"🔍 找到 {validFiles.Count} 个 Excel 文件，开始转换...\n");

            int successCount = 0;
            int failCount = 0;

            foreach (string excelFile in validFiles)
            {
                if (ConvertSingleFile(excelFile))
                    successCount++;
                else
                    failCount++;
            }

            Log($"\n========================================");
            Log($"✅ 转换完成！成功: {successCount}, 失败: {failCount}");
            Log($"========================================\n");

            AssetDatabase.Refresh();
        }

        /// <summary>
        /// 转换当前在 Project 窗口中选中的 Excel 文件
        /// </summary>
        private void ConvertSelectedExcelFiles()
        {
            var selectedObjects = Selection.objects;
            int successCount = 0;
            int failCount = 0;
            int totalValid = 0;

            foreach (var obj in selectedObjects)
            {
                string assetPath = AssetDatabase.GetAssetPath(obj);
                if (string.IsNullOrEmpty(assetPath)) continue;
                if (!assetPath.EndsWith(".xlsx")) continue;

                totalValid++;
                string fullPath = Path.Combine(Directory.GetCurrentDirectory(), assetPath);
                if (ConvertSingleFile(fullPath))
                    successCount++;
                else
                    failCount++;
            }

            if (totalValid == 0)
            {
                Log("⚠️ 请在 Project 窗口中选中一个或多个 .xlsx 文件。");
                return;
            }

            Log($"\n========================================");
            Log($"✅ 选中文件转换完成！成功: {successCount}, 失败: {failCount}");
            Log($"========================================\n");

            AssetDatabase.Refresh();
        }

        /// <summary>
        /// 转换单个 Excel 文件并输出到 Json 文件夹
        /// </summary>
        private bool ConvertSingleFile(string excelFilePath)
        {
            string fileName = Path.GetFileNameWithoutExtension(excelFilePath);
            Log($"📄 正在转换: {fileName}.xlsx");

            try
            {
                string jsonContent = ExcelToJsonConverter.ConvertExcelToJson(excelFilePath);

                if (string.IsNullOrEmpty(jsonContent))
                {
                    Log($"  ❌ 转换失败（内容为空）: {fileName}");
                    return false;
                }

                string fullJsonPath = Path.Combine(
                    Directory.GetCurrentDirectory(), _jsonOutputPath);

                if (!Directory.Exists(fullJsonPath))
                {
                    Directory.CreateDirectory(fullJsonPath);
                    Log($"  📁 已创建输出目录: {_jsonOutputPath}");
                }

                string jsonFilePath = Path.Combine(fullJsonPath, $"{fileName}.json");
                File.WriteAllText(jsonFilePath, jsonContent, System.Text.Encoding.UTF8);

                Log($"  ✅ 成功 → {_jsonOutputPath}/{fileName}.json");
                return true;
            }
            catch (System.Exception ex)
            {
                Log($"  ❌ 异常: {ex.Message}");
                Debug.LogException(ex);
                return false;
            }
        }

        private void Log(string message)
        {
            _logMessages += message + "\n";
            Debug.Log($"[ExcelToJson] {message}");
            Repaint();
        }
    }
}