using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;
using UnityEngine;

namespace ExcelToJson
{
    public static class ExcelToJsonConverter
    {
        /// <summary>
        /// 将单个 Excel 文件转换为 JSON 字符串
        /// 规则：第1行为字段名，第2行为字段类型（int, float, string, bool, int[], float[], string[]），
        ///       第3行起为数据行
        /// </summary>
        public static string ConvertExcelToJson(string excelFilePath)
        {
            if (!File.Exists(excelFilePath))
            {
                Debug.LogError($"[ExcelToJson] 文件不存在: {excelFilePath}");
                return null;
            }

            using (var package = new ExcelPackage(new FileInfo(excelFilePath)))
            {
                var worksheet = package.Workbook.Worksheets[1];
                if (worksheet == null)
                {
                    Debug.LogError($"[ExcelToJson] 工作表为空: {excelFilePath}");
                    return null;
                }

                int rowCount = worksheet.Dimension.Rows;
                int colCount = worksheet.Dimension.Columns;

                if (rowCount < 3)
                {
                    Debug.LogWarning($"[ExcelToJson] 数据行不足（至少需要3行: 字段名、类型、数据）: {excelFilePath}");
                    return null;
                }

                // 第1行：字段名
                string[] fieldNames = new string[colCount];
                for (int col = 1; col <= colCount; col++)
                {
                    fieldNames[col - 1] = worksheet.Cells[1, col].Text.Trim();
                }

                // 第2行：字段类型
                string[] fieldTypes = new string[colCount];
                for (int col = 1; col <= colCount; col++)
                {
                    fieldTypes[col - 1] = worksheet.Cells[2, col].Text.Trim().ToLower();
                }

                // 第3行起：数据
                var sb = new StringBuilder();
                sb.AppendLine("[");

                for (int row = 3; row <= rowCount; row++)
                {
                    // 跳过完全空行
                    bool isEmptyRow = true;
                    for (int col = 1; col <= colCount; col++)
                    {
                        if (!string.IsNullOrWhiteSpace(worksheet.Cells[row, col].Text))
                        {
                            isEmptyRow = false;
                            break;
                        }
                    }
                    if (isEmptyRow) continue;

                    sb.Append("  {");
                    for (int col = 1; col <= colCount; col++)
                    {
                        string fieldName = fieldNames[col - 1];
                        string fieldType = fieldTypes[col - 1];
                        string cellValue = worksheet.Cells[row, col].Text.Trim();

                        if (string.IsNullOrEmpty(fieldName)) continue;

                        if (col > 1) sb.Append(",");

                        sb.Append($"\"{fieldName}\":");
                        sb.Append(FormatValue(cellValue, fieldType));
                    }
                    sb.Append("}");

                    if (row < rowCount)
                        sb.AppendLine(",");
                    else
                        sb.AppendLine();
                }

                sb.AppendLine("]");
                return sb.ToString();
            }
        }

        /// <summary>
        /// 根据类型格式化值
        /// </summary>
        private static string FormatValue(string value, string type)
        {
            if (string.IsNullOrEmpty(value))
            {
                return type switch
                {
                    "int" => "0",
                    "float" => "0.0",
                    "bool" => "false",
                    "string" => "\"\"",
                    "int[]" => "[]",
                    "float[]" => "[]",
                    "string[]" => "[]",
                    _ => "null"
                };
            }

            switch (type)
            {
                case "int":
                    return int.TryParse(value, out int intVal) ? intVal.ToString() : "0";

                case "float":
                    return float.TryParse(value, out float floatVal)
                        ? floatVal.ToString(System.Globalization.CultureInfo.InvariantCulture)
                        : "0.0";

                case "bool":
                    string lower = value.ToLower();
                    return (lower == "true" || lower == "1" || lower == "yes") ? "true" : "false";

                case "string":
                    return $"\"{EscapeJsonString(value)}\"";

                case "int[]":
                    return FormatArray(value, "int");

                case "float[]":
                    return FormatArray(value, "float");

                case "string[]":
                    return FormatArray(value, "string");

                default:
                    return $"\"{EscapeJsonString(value)}\"";
            }
        }

        /// <summary>
        /// 格式化数组类型，支持 | 或 , 分隔
        /// </summary>
        private static string FormatArray(string value, string elementType)
        {
            if (string.IsNullOrEmpty(value)) return "[]";

            // 支持 | 和 , 作为分隔符
            char separator = value.Contains('|') ? '|' : ',';
            string[] parts = value.Split(separator);
            var sb = new StringBuilder();
            sb.Append("[");

            for (int i = 0; i < parts.Length; i++)
            {
                string part = parts[i].Trim();
                if (string.IsNullOrEmpty(part)) continue;

                if (i > 0) sb.Append(",");

                switch (elementType)
                {
                    case "int":
                        sb.Append(int.TryParse(part, out int iv) ? iv.ToString() : "0");
                        break;
                    case "float":
                        sb.Append(float.TryParse(part, out float fv)
                            ? fv.ToString(System.Globalization.CultureInfo.InvariantCulture)
                            : "0.0");
                        break;
                    case "string":
                        sb.Append($"\"{EscapeJsonString(part)}\"");
                        break;
                }
            }

            sb.Append("]");
            return sb.ToString();
        }

        /// <summary>
        /// 转义 JSON 特殊字符
        /// </summary>
        private static string EscapeJsonString(string str)
        {
            return str
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\n", "\\n")
                .Replace("\r", "\\r")
                .Replace("\t", "\\t");
        }
    }
}