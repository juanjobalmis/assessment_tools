using OfficeOpenXml;
using System;
using System.IO;

namespace SheetWrapper
{
    public partial class Book : IDisposable
    {
        private readonly ExcelPackage book;

        public Sheet MainSheet
        {
            get { return new Sheet(book.Workbook.Worksheets[0]); }
        }
        public string FileName
        {
            get { return book.File.Name; }
        }

        public Book(string path, bool mustExist)
        {
            try
            {
                #pragma warning disable CS0618
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                #pragma warning restore CS0618
            }
            catch
            {
            }

            try
            {
                var licenseProp = typeof(ExcelPackage).GetProperty("License");
                if (licenseProp != null)
                {
                    var licenseObj = licenseProp.GetValue(null);
                    if (licenseObj != null)
                    {
                        var setNonCommPersonal = licenseObj.GetType().GetMethod("SetNonCommercialPersonal", new[] { typeof(string) });
                        if (setNonCommPersonal != null)
                        {
                            setNonCommPersonal.Invoke(licenseObj, new object[] { "NonCommercial" });
                        }
                        else
                        {
                            var setNonCommOrg = licenseObj.GetType().GetMethod("SetNonCommercialOrganization", new[] { typeof(string) });
                            if (setNonCommOrg != null)
                            {
                                setNonCommOrg.Invoke(licenseObj, new object[] { "NonCommercial" });
                            }
                        }
                    }
                }
            }
            catch
            {
            }
            FileInfo fi = new FileInfo(path);
            if (!mustExist && fi.Exists)
                fi.Delete();
            if (mustExist && !fi.Exists)
                throw new SpreadSheetException($"Book {fi.FullName} Not Found");

            try
            {
                book = new ExcelPackage(fi);                
            }
            catch (Exception e)
            {
                throw new SpreadSheetException($"There is some problem loading or creating the book {fi.FullName}", e);
            }
        }

        public Sheet AddSheet(string name)
        {
            return new Sheet(book.Workbook.Worksheets.Add(name));
        }
        public CellStyle AddStyle(string name)
        {
            return new CellStyle(book.Workbook.Styles.CreateNamedStyle(name).Style);
        }

        public void Calculate()
        {
            book.Workbook.Calculate();
        }

        public void Save()
        {
            book.Save();
        }

        public void Dispose()
        {
            if (book != null)
                book.Dispose();
        }
    }
}
