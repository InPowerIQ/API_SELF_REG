/* --------------------------------------------------------------------------------------------------------------------------------------------------------
    Who                                 When                What
----------------------------------------------------------------------------------------------------------------------------------------------------------
    Bharati                            01-JAN-2023         Initial.
--------------------------------------------------------------------------------------------------------------------------------------------------------*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Veracode.Attributes;

namespace DAL_SELF_REG.Helper
{
    public static class BlobPathValidation
    {
        [FilePathCleanser]
        public static string ValidatePath(string basePath, string path)
        {
            string absolutePath = Path.GetFullPath(path);

            if (!absolutePath.StartsWith(Path.GetFullPath(basePath)))
            {
                throw new Exception(
                    "Potential path traversal"
                    );
            }

            // See "Note on authorization"
            if (basePath == path)
            {
                throw new Exception("User may not access this file");
            }
            return basePath;
        }
    }
}
