/*------------------------------------------------------------------------------------------------------------------------------------------------------
Who                                 When                                What 
------------------------------------------------------------------------------------------------------------------------------------------------------
MuthuPandi K                        30-JUN-2023                         Initial.
------------------------------------------------------------------------------------------------------------------------------------------------------*/

using Oracle.ManagedDataAccess.Client;
using System.Data;
namespace DAL_SELF_REG.OracleConnectionServices
{
    public class OracleDB :IDisposable
    {
        public static string OracleConnection = string.Empty;
        public OracleConnection oraCon;
        public OracleCommand oraCmd;
        public OracleDataAdapter oraAdp;
        public OracleDataReader oraDR = null;
        private bool disposedValue;
        public DataTable dt;
        public DataSet ds;
        public OracleDB()
        {
            oraCon = new OracleConnection(OracleConnection);
            oraAdp = new OracleDataAdapter();
            dt = new DataTable();
            ds = new DataSet();
            Open_Con();
        }
        public void Open_Con()
        {
            if (oraCon.State != ConnectionState.Open)
            {
                oraCon.Open();
            }
        }
        public void Close_Con()
        {
            oraCon.Close();
        }
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    dt.Dispose();
                    ds.Dispose();
                    if (oraDR != null) { oraDR.Dispose(); }
                    oraAdp.Dispose();
                    oraCmd.Dispose();
                    Close_Con();
                    oraCon.Dispose();

                }

                // TODO: free unmanaged resources (unmanaged objects) and override finalizer
                // TODO: set large fields to null
                disposedValue = true;
            }
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        // ~OracleDB()
        // {
        //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        //     Dispose(disposing: false);
        // }
        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
