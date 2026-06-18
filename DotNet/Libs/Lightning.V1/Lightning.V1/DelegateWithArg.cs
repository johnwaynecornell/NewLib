// MIT License
// Copyright (c) 2024 John W. Cornell
// See LICENSE file in the project root for full license information.

namespace Lightning
{
	public abstract class DelegateWithArg
	{
		public abstract void Invoke();
	}
	
	public class DelegateWithArg<T> : DelegateWithArg
	{
		public ArgumentDelegate<T?> Delegate;
		public T? Argument;

		public DelegateWithArg (ArgumentDelegate<T?> Delegate, T? Argument)
		{
			this.Delegate = Delegate;
			this.Argument = Argument;
		}

		public override void Invoke()
		{
			Delegate (Argument);
		}
	}
}

