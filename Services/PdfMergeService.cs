using System;
using System.IO;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace PDFInterleavedMerge.Services
{
    /// <summary>
    /// 提供 PDF 交叉合并功能的逻辑服务
    /// </summary>
    public class PdfMergeService
    {
        public delegate void LogHandler(string message);
        public event LogHandler? OnLog;

        private void Log(string message)
        {
            OnLog?.Invoke($"{DateTime.Now:HH:mm:ss} - {message}");
        }

        /// <summary>
        /// 将两个 PDF 文件交叉合并
        /// PDF A: 奇数页 (1, 3, 5...)
        /// PDF B: 偶数页 (倒序: N, N-2, ... 2)
        /// </summary>
        /// <param name="pathA">PDF A 文件路径</param>
        /// <param name="pathB">PDF B 文件路径</param>
        /// <param name="outputPath">输出文件路径</param>
        public void MergeInterleaved(string pathA, string pathB, string outputPath)
        {
            Log("开始合并任务...");

            if (!File.Exists(pathA)) throw new FileNotFoundException("找不到文件 A", pathA);
            if (!File.Exists(pathB)) throw new FileNotFoundException("找不到文件 B", pathB);

            using (PdfDocument inputDocumentA = PdfReader.Open(pathA, PdfDocumentOpenMode.Import))
            using (PdfDocument inputDocumentB = PdfReader.Open(pathB, PdfDocumentOpenMode.Import))
            using (PdfDocument outputDocument = new PdfDocument())
            {
                int countA = inputDocumentA.PageCount;
                int countB = inputDocumentB.PageCount;
                int totalPages = countA + countB;

                Log($"文件 A 页数: {countA}, 文件 B 页数: {countB}, 预期总页数: {totalPages}");

                // 验证页数逻辑
                // 奇数页总数应该是 ceil(total/2), 偶数页应该是 floor(total/2)
                int expectedA = (totalPages + 1) / 2;
                int expectedB = totalPages / 2;

                if (countA != expectedA || countB != expectedB)
                {
                    Log($"警告: 页数不符合严格的奇偶对齐。A 应为 {expectedA} 页, 实际 {countA}; B 应为 {expectedB} 页, 实际 {countB}。");
                }

                for (int i = 1; i <= totalPages; i++)
                {
                    if (i % 2 != 0)
                    {
                        // 奇数页: 从 A 正序获取
                        int indexA = (i - 1) / 2;
                        if (indexA < countA)
                        {
                            outputDocument.AddPage(inputDocumentA.Pages[indexA]);
                        }
                    }
                    else
                    {
                        // 偶数页: 从 B 倒序获取
                        // 假设 B 是 N, N-2, ... 2 (倒序)
                        // 第一张偶数页 (i=2) 应该是 B 的最后一页
                        // 公式: indexB = countB - (i / 2)
                        int indexB = countB - (i / 2);
                        if (indexB >= 0 && indexB < countB)
                        {
                            outputDocument.AddPage(inputDocumentB.Pages[indexB]);
                        }
                    }
                }

                outputDocument.Save(outputPath);
                Log($"合并完成！保存至: {outputPath}");
            }
        }
    }
}
