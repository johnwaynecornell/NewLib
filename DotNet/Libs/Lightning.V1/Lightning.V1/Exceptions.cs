// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.
using System;

namespace Lightning
{
    public class LightningException : Exception
    {
        public LightningException()
            : base()
        {
        }

        public LightningException(String Message)
            : base(Message)
        {
        }

        public LightningException(String Message, Exception innerException)
            : base(Message, innerException)
        {
        }

        public LightningException(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
            : base(info, context)
        {
        }

        public class InformationNotFoundOrDoesNotExist : LightningException
        {
            public InformationNotFoundOrDoesNotExist()
            : base()
            {
            }

            public InformationNotFoundOrDoesNotExist(String Message)
                : base(Message)
            {
            }

            public InformationNotFoundOrDoesNotExist(String Message, Exception innerException)
                : base(Message, innerException)
            {
            }

            public InformationNotFoundOrDoesNotExist(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
                : base(info, context)
            {
            }

        }

        public class RequisitNotMet : LightningException
        {
            public RequisitNotMet()
            : base()
            {
            }

            public RequisitNotMet(String Message)
                : base(Message)
            {
            }

            public RequisitNotMet(String Message, Exception innerException)
                : base(Message, innerException)
            {
            }

            public RequisitNotMet(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context)
                : base(info, context)
            {
            }
        }

    }
}
