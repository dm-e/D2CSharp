using System;
using static System.Messaging.MessagingImplementation;
using static System.Messaging.MessagingInterface;
using static System.SystemInterface;

namespace System
{

namespace Messaging
{

/*
  D2C Runtime Library (RTL)

  This C# source file is a runtime counterpart of the shared Delphi
  mock interfaces used by the source code converters developed by t2t-soft.
  The shared interfaces serve as the basis for generating mock implementations
  in various target languages. This file targets C# and may contain manually
  completed runtime functionality.

  The shared mock interfaces were originally developed for D2CSharp.
  They are based on publicly available API documentation and independently
  developed declarations, rather than proprietary Embarcadero RTL
  implementation source code.

  Copyright (c) 2026 Dr. Detlef Meyer-Eltz, t2t-soft
  SPDX-License-Identifier: Apache-2.0

  Licensed under the Apache License, Version 2.0 (the "License");
  you may not use this file except in compliance with the License.
  You may obtain a copy of the License at

      https://www.apache.org/licenses/LICENSE-2.0

  Unless required by applicable law or agreed to in writing, software
  distributed under the License is distributed on an "AS IS" BASIS,
  WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
  See the License for the specific language governing permissions and
  limitations under the License.

  Part of the shared runtime library infrastructure of t2t-soft.
  See LICENSE and NOTICE.

  Unit-specific notes:

  Provides message types and signatures. Message dispatch and subscription management remain unimplemented.
*/


public class MessagingInterface
{

	public class TMessageBase : TObject
	{


		public TMessageBase() {}
	}	

  // Generic message whose payload may be a value or reference type.

	public class TMessage<T> : TMessageBase
	{
		private T FValue;
		public TMessage(T AValue){}
		/*property Value : T read FValue;*/
		public T Value
		{
			get
			{
				return FValue;
			}
		}

		public TMessage() {}
	}	

  // A message that can optionally own its object payload.

	public class TObjectMessage<T> : TMessage<T>
		where T: class
	{
		private bool FOwnsObject;
		public TObjectMessage(T AValue, bool AOwnsObject = true)
		:		base(AValue)
		{
			//# base.Create(AValue);
			FOwnsObject = AOwnsObject;
		}
		public override void Destroy()
		{
			if(!FDisposed)
			{

  // No ownership handling in the mock.
				base.Destroy();
			}
		}
		/*property OwnsObject : bool read FOwnsObject;*/
		public bool OwnsObject
		{
			get
			{
				return FOwnsObject;
			}
		}

		public TObjectMessage() {}
	}	

	public class TMessageManager : TObject
	{
		private static TMessageManager FDefaultManager;
		private static TMessageManager GetDefaultManager()
		{
			TMessageManager result = default;
  // The mock deliberately does not create a global manager.
			result = FDefaultManager;
			return result;
		}
		public TMessageManager()
		{
			;
		}
		/*property DefaultManager : TMessageManager read GetDefaultManager;*/
		public static TMessageManager DefaultManager
		{
			get
			{
				return GetDefaultManager();
			}
		}
		public virtual int SubscribeToMessage(TClass AMessageClass, TMessageListener AListener)
		{
			int result = 0;
			result = 0;
			return result;
		}
		public virtual int SubscribeToMessage(TClass AMessageClass, TMessageListenerMethod AListenerMethod)
		{
			int result = 0;
			result = 0;
			return result;
		}
		public virtual void Unsubscribe(TClass AMessageClass, int Id, bool Immediate = false)
		{
		}
		public virtual void Unsubscribe(TClass AMessageClass, TMessageListener AListener, bool Immediate = false)
		{
		}
		public virtual void Unsubscribe(TClass AMessageClass, TMessageListenerMethod AListenerMethod, bool Immediate = false)
		{
		}
		public void SendMessage(TObject Sender, TMessageBase AMessage)
		{
		}
		public virtual void SendMessage(TObject Sender, TMessageBase AMessage, bool ADispose)
		{
		}
	}	
  // Base class for messages without a payload.


  // Listener signatures: a method of an object or an anonymous method.
public delegate void TMessageListenerMethod(TObject Sender, TMessageBase M);
public delegate void TMessageListener(TObject Sender, TMessageBase M);
	
} // class MessagingInterface


file class MessagingImplementation
{

            public class TMessage<T> : TMessageBase
            {
                private T FValue;

                public TMessage(T AValue)
                {
                    FValue = AValue;
                }

                public T Value => FValue;
            }
        } // class MessagingImplementation

}  // namespace Messaging

}  // namespace System

