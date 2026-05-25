using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using CsvHelper;
using System.Globalization;
using iTextSharp.text;
using iTextSharp.text.pdf;
using SmartAttendanceManagementSystem.Models;

namespace SmartAttendanceManagementSystem.Services
{
    public class ExportService
    {
        public void ExportToCsv(List<Attendance> attendanceList, string filePath)
        {
            try
            {
                using (var writer = new StreamWriter(filePath))
                using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
                {
                    csv.WriteRecords(attendanceList);
                }
                MessageBox.Show("CSV Exported Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting CSV: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ExportToPdf(List<Attendance> attendanceList, string filePath)
        {
            try
            {
                Document doc = new Document();
                PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                doc.Open();

                Paragraph title = new Paragraph("Attendance Report\n\n", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16));
                title.Alignment = Element.ALIGN_CENTER;
                doc.Add(title);

                PdfPTable table = new PdfPTable(5);
                table.AddCell("Employee ID");
                table.AddCell("Name");
                table.AddCell("Date");
                table.AddCell("In Time");
                table.AddCell("Out Time");

                foreach (var record in attendanceList)
                {
                    table.AddCell(record.EmployeeId);
                    table.AddCell(record.EmployeeName);
                    table.AddCell(record.AttendanceDate.ToShortDateString());
                    table.AddCell(record.InTime?.ToString() ?? "-");
                    table.AddCell(record.OutTime?.ToString() ?? "-");
                }

                doc.Add(table);
                doc.Close();

                MessageBox.Show("PDF Exported Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
