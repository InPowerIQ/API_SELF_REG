/* --------------------------------------------------------------------------------------------------------------------------------------------------------
    Who                                 When                What
----------------------------------------------------------------------------------------------------------------------------------------------------------
    Vignesh AB                        26-Feb-2023         Initial.
--------------------------------------------------------------------------------------------------------------------------------------------------------*/

namespace DAL_SELF_REG.Helper
{
    public class AttachmentByte
    {
        public byte[] BufferedStream(Stream stream)
        {
            byte[] bytes;
            using (var bufferedStream = new BufferedStream(stream))
            {
                using var memoryStream = new MemoryStream();
                bufferedStream.CopyTo(memoryStream);
                bytes = memoryStream.ToArray();
            }
            return bytes;
        }
    }
}
