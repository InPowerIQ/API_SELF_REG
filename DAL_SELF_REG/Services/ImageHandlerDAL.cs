/*                         
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Who                      			        When                                What 
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Muthupandi K                               10-APR-2023              		    Initial
                    
-------------------------------------------------------------------------------------------------------------------------------------------------------------------------*/
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using System.Drawing;
using System.Drawing.Imaging;
using System.Data;
using DAL_SELF_REG.Helper;
using DAL_SELF_REG.OracleConnectionServices;

namespace DAL_SELF_REG.Services
{
    public class ImageHandlerDAL
    {
        public IConfiguration _configuration { get; set; }
        public IHttpContextAccessor _currentHttpContext { get; set; }
        private IWebHostEnvironment _hostEnvironment { get; set; }


        public ImageHandlerDAL(
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment hostEnvironment)
        {
            _configuration = configuration;
            _currentHttpContext = httpContextAccessor;
            _hostEnvironment = hostEnvironment;
        }

        public Tuple<string,string, string> ProcessRequestlogo(HttpContext context,  string Token)
        {

            string imageData = "", pmsg = "", fpath = "", empname = "";
            try
            {
                if (Token != "")
                {
                    // OracleParameter imgFilename;

                    using (OracleDB oracle = new OracleDB())
                    {
                        oracle.oraCmd = new OracleCommand(Procedures.SELF_REG_GET_LOGO, oracle.oraCon);
                        oracle.oraCmd.BindByName = true;
                        oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                        oracle.oraCmd.Parameters.Add("P_TOKEN", OracleDbType.Varchar2).Value = Token;
                        oracle.oraCmd.Parameters.Add("P_BLOB_PATH", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        oracle.oraCmd.Parameters.Add("P_OUT_NAME", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        oracle.oraCmd.Parameters.Add("P_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                        oracle.oraCmd.CommandTimeout = 0;
                        oracle.oraCmd.ExecuteNonQuery();
                        fpath = oracle.oraCmd.Parameters["P_BLOB_PATH"].Value.ToString();
                        empname = oracle.oraCmd.Parameters["P_OUT_NAME"].Value.ToString();
                        pmsg = oracle.oraCmd.Parameters["P_MESSAGE"].Value.ToString();
                       
                    }

                    if (fpath == null || fpath == "")
                    {
                        return new Tuple<string, string, string>(pmsg, imageData, empname);
                    }

                    string strPath = "";
                    using (OracleDB oracle = new OracleDB())
                    {
                        oracle.oraCmd = new OracleCommand(Procedures.SELF_REG_GET_BLOB_DIR, oracle.oraCon);
                        oracle.oraCmd.BindByName = true;
                        oracle.oraCmd.CommandType = CommandType.StoredProcedure;
                        OracleParameter retval = new OracleParameter("retVal", OracleDbType.Varchar2, 2000);
                        retval.Direction = ParameterDirection.ReturnValue;
                        oracle.oraCmd.Parameters.Add(retval);
                        oracle.oraCmd.CommandTimeout = 0;
                        oracle.oraCmd.ExecuteNonQuery();
                        strPath = retval.Value.ToString();
                    }
                    //wsCommonServicesSoapClient wsCommonServicesSoapClient = new wsCommonServicesSoapClient(new EndpointConfiguration());
                    //strPath = wsCommonServicesSoapClient.GetBlobDirectory();
                    strPath = strPath.TrimEnd('/');
                    strPath = strPath.Replace("..", "");
                    if (strPath != "ERROR")
                    {
                         //string strFilePath = strPath + fpath.ToString().Trim();
                        string strFilePath = fpath.ToString().Trim();
                        strFilePath = strFilePath.Replace("..", "");
                        if (System.IO.File.Exists(strFilePath))
                        {
                            //byte[] byteOldImage = File.ReadAllBytes(strFilePath);
                            // byte[] byteOldImage = File.ReadAllBytes(Path.Combine(BlobPathValidation.ValidatePath(strPath, strFilePath), imgFilename.Value.ToString().Trim()));
                            byte[] byteOldImage = File.ReadAllBytes(Path.Combine(BlobPathValidation.ValidatePath(strPath, strFilePath), fpath.ToString().Trim()));
                            if (byteOldImage != null)
                            {
                                System.IO.MemoryStream stream = new System.IO.MemoryStream(byteOldImage, true);
                                stream.Write(byteOldImage, 0, byteOldImage.Length);

                                // Create a bitmap from the stream
                                Bitmap bmp = new Bitmap(stream);

                                Size new_size = new Size();
                                var outputWidthSize = 150;
                                var outputHeightSize = 150;
                                double heightCnt;

                                if (bmp.Height > 150)
                                {
                                    heightCnt = bmp.Height / (double)150;
                                    new_size.Height = outputHeightSize;
                                    new_size.Width = (int)(bmp.Width / heightCnt);
                                }
                                else
                                {
                                    new_size.Height = bmp.Height;
                                    new_size.Width = bmp.Width;
                                }

                                Bitmap bmNewImage = new Bitmap((Bitmap)System.Drawing.Image.FromStream(stream, true, false));
                                Bitmap bnDispImage = new Bitmap(bmNewImage.GetThumbnailImage(new_size.Width, new_size.Height, null, IntPtr.Zero));
                                using (MemoryStream mStream = new MemoryStream())
                                {
                                    bnDispImage.Save(mStream, ImageFormat.Png);
                                    byte[] data = mStream.ToArray();
                                    imageData = Convert.ToBase64String(data);
                                    bnDispImage.Dispose();
                                    bmNewImage.Dispose();
                                    stream.Dispose();
                                    stream.Close();
                                    mStream.Dispose();
                                    mStream.Close();

                                }
                            }
                            else
                            {
                                imageData = BlankImage(context);
                            }
                       }

                    }
                    else
                    {
                        imageData = "Problem in getting Blob Directory Location. Please contact Administrator.";
                    }

                    return new Tuple<string, string, string>(pmsg, imageData, empname);
                }
                else
                {
                    imageData = BlankImage(context);
                    return new Tuple<string, string, string>(pmsg, imageData, empname);
                }
            }
            catch (Exception ex)
            {
                return new Tuple<string, string, string>(ex.Message.ToString(), imageData, empname);
            }

        }

        public string BlankImage(HttpContext context)
        {
            string imageData = "";
            string wwwPath = _hostEnvironment.WebRootPath;
            if (wwwPath == null)
            {
                wwwPath = "";
            }
            string contentPath = _hostEnvironment.ContentRootPath;

            string FileToResize = Path.Combine(wwwPath, "/Picture/blank_profile.jpg");
            byte[] byteOldImage = File.ReadAllBytes(FileToResize);

            if (byteOldImage.Length > 0)
            {
                System.IO.MemoryStream msOldImage = new System.IO.MemoryStream(byteOldImage, true);
                msOldImage.Write(byteOldImage, 0, byteOldImage.Length);

                Bitmap bmpOldImage = new Bitmap(msOldImage);
                Size newSize = getImageSize(bmpOldImage);
                float oldHorResolution = bmpOldImage.HorizontalResolution;
                float oldVerResolution = bmpOldImage.VerticalResolution;
                ImageFormat newImageFormat = getImageFormat(bmpOldImage);
                Bitmap bitMapNewImg = ResizeBitmap(bmpOldImage, newSize.Height, newSize.Width);
                // 
                MemoryStream msNewImage = new MemoryStream();
                bitMapNewImg.Save(msNewImage, ImageFormat.Jpeg);
                byte[] data = msNewImage.ToArray();
                imageData = Convert.ToBase64String(data);
                // Dispose BitMap
                bmpOldImage.Dispose();
                bitMapNewImg.Dispose();
                // Close the stream
                msOldImage.Dispose();
                msOldImage.Close();
                msNewImage.Dispose();
                msNewImage.Close();
            }
            GC.Collect();
            return imageData;
        }

        public static Bitmap ResizeBitmap(Bitmap originalBitmap, int requiredHeight, int requiredWidth)
        {
            int[] heightWidthRequiredDimensions;

            // Pass dimensions to worker method depending on image type required
            heightWidthRequiredDimensions = WorkDimensions(originalBitmap.Height, originalBitmap.Width, requiredHeight, requiredWidth);
            // heightWidthRequiredDimensions = WorkDimensions(requiredHeight, requiredWidth, requiredHeight, requiredWidth)

            Bitmap resizedBitmap = new Bitmap(heightWidthRequiredDimensions[1], heightWidthRequiredDimensions[0]);

            float oldHorResolution = originalBitmap.HorizontalResolution;
            float oldVerResolution = originalBitmap.VerticalResolution;

            resizedBitmap.SetResolution(oldVerResolution, oldHorResolution);

            Graphics graphic = Graphics.FromImage(resizedBitmap);

            graphic.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            graphic.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            graphic.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            graphic.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;        // 
            graphic.DrawImage(originalBitmap, 0, 0, resizedBitmap.Width, resizedBitmap.Height);
            graphic.Dispose();
            originalBitmap.Dispose();

            return resizedBitmap;
        }

        private static int[] WorkDimensions(int originalHeight, int originalWidth, int requiredHeight, int requiredWidth)
        {
            int imgHeight = 0;
            int imgWidth = 0;

            imgWidth = requiredWidth;
            imgHeight = requiredHeight;

            int requiredHeightLocal = originalHeight;
            int requiredWidthLocal = originalWidth;

            double ratio = 0;

            // Check height first
            // If original height exceeds maximum, get new height and work ratio.
            if (originalHeight > imgHeight)
            {
                ratio = double.Parse((System.Convert.ToDouble(imgHeight) / System.Convert.ToDouble(originalHeight)).ToString());
                requiredHeightLocal = imgHeight;
                requiredWidthLocal = System.Convert.ToInt32(System.Convert.ToDecimal(originalWidth) * System.Convert.ToDecimal(ratio));
            }

            // Check width second. It will most likely have been sized down enough
            // in the previous if statement. If not, change both dimensions here by width.
            // If new width exceeds maximum, get new width and height ratio.
            if (requiredWidthLocal >= imgWidth)
            {
                ratio = double.Parse((System.Convert.ToDouble(imgWidth) / System.Convert.ToDouble(originalWidth)).ToString());
                requiredWidthLocal = imgWidth;
                requiredHeightLocal = System.Convert.ToInt32(System.Convert.ToDouble(originalHeight) * System.Convert.ToDouble(ratio));
            }

            int[] heightWidthDimensionArr = new[] { requiredHeightLocal, requiredWidthLocal };

            return heightWidthDimensionArr;
        }

        // Get Image format for display
        private ImageFormat getImageFormat(Bitmap bitmapOldImage)
        {
            ImageFormat imageFormat = bitmapOldImage.RawFormat;
            ImageFormat newImageFormat = System.Drawing.Imaging.ImageFormat.Jpeg;
            if (imageFormat.Equals(ImageFormat.Bmp))
                newImageFormat = System.Drawing.Imaging.ImageFormat.Bmp;
            else if (imageFormat.Equals(ImageFormat.Emf))
                newImageFormat = System.Drawing.Imaging.ImageFormat.Emf;
            else if (imageFormat.Equals(ImageFormat.Exif))
                newImageFormat = System.Drawing.Imaging.ImageFormat.Exif;
            else if (imageFormat.Equals(ImageFormat.Gif))
                newImageFormat = System.Drawing.Imaging.ImageFormat.Jpeg;
            else if (imageFormat.Equals(ImageFormat.Icon))
                newImageFormat = System.Drawing.Imaging.ImageFormat.Icon;
            else if (imageFormat.Equals(ImageFormat.Jpeg))
                newImageFormat = System.Drawing.Imaging.ImageFormat.Jpeg;
            else if (imageFormat.Equals(ImageFormat.MemoryBmp))
                newImageFormat = System.Drawing.Imaging.ImageFormat.MemoryBmp;
            else if (imageFormat.Equals(ImageFormat.Png))
                newImageFormat = System.Drawing.Imaging.ImageFormat.Png;
            else if (imageFormat.Equals(ImageFormat.Tiff))
                newImageFormat = System.Drawing.Imaging.ImageFormat.Tiff;
            else if (imageFormat.Equals(ImageFormat.Wmf))
                newImageFormat = System.Drawing.Imaging.ImageFormat.Wmf;
            return imageFormat;
        }

        // Get Image size for display
        public Size getImageSize(Bitmap bitmapOldImage)
        {
            Size new_size = new Size();
            var outputWidthSize = 150;
            var outputHeightSize = 150;
            int heightCnt = 0;
            if (bitmapOldImage.Height > 150)
            {
                heightCnt = bitmapOldImage.Height / 150;
                new_size.Height = outputHeightSize;
            }
            else
                new_size.Height = bitmapOldImage.Height;


            if (bitmapOldImage.Width > 150)
                new_size.Width = Convert.ToInt32(bitmapOldImage.Width / heightCnt);
            else
                new_size.Width = (int)(bitmapOldImage.Width / heightCnt);
            return new_size;
        }


        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}
