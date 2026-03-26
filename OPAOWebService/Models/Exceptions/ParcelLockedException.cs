using OPAOWebService.Models.DataContracts;
using System;
using System.Runtime.Serialization;

namespace OPAOWebService.Models.Exceptions
{
    /// <summary>
    /// Thrown when a requested parcel (e.g., Database record) is locked by another user.
    /// </summary>
    /// <remarks>
    /// <para><strong>Author:</strong> Joseph Adogeri</para>
    /// <para><strong>Since:</strong> 20-MAR-2026</para>
    /// <para><strong>Version:</strong> 1.0.0</para>
    /// <para><strong>File:</strong> ParcelLockedException.cs</para>
    /// </remarks>

    [Serializable]
    public class ParcelLockedException : Exception
    {
        // Store the object itself (make sure the Info class is also [Serializable])
        public Info LockedInfo { get; set; }
        public string FileName { get; set; }

        public ParcelLockedException() : base() { }

        public ParcelLockedException(string message) : base(message) { }

        // THE UPDATED CONSTRUCTOR: Just pass the Info object and the filename
        public ParcelLockedException(Info info, string fileName)
            : base(info?.Msg ?? "Record is locked.")
        {
            this.LockedInfo = info;
            this.FileName = fileName;
        }

        public ParcelLockedException(string message, Exception inner) : base(message, inner) { }

        // Serialization for ASMX / Cross-process
        protected ParcelLockedException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            if (info != null)
            {
                this.LockedInfo = (Info)info.GetValue("LockedInfo", typeof(Info));
                this.FileName = info.GetString("FileName");
            }
        }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);
            info.AddValue("LockedInfo", this.LockedInfo);
            info.AddValue("FileName", this.FileName);
        }
    }

}
