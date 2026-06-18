LONG BufferCount = 0;

const int BufferSize = 64;

class InterlockedBuffer
{
public:
	void *Memory[BufferSize];
	volatile InterlockedBuffer *Next;

	InterlockedBuffer(void);

	void *Read(void)
	{
		void *Value;
		void **Address = Memory;
		
		for (int i=0; i<BufferSize; i++)
		{
#ifdef _X86_
			Value = (void *) InterlockedExchange((LONG *) Address, 0);
#else
			Value = (void *) InterlockedExchange64((LONGLONG *) Address, 0);
#endif
			if (Value != NULL) return Value;
			Address++;
		}

		return Value;
		/*
		
		_asm
		{
			mov ecx, 256
			mov esi, Address		
head:
			mov edx, 0
			LOCK XCHG [esi], edx
			cmp edx,0
			jne success
			add esi, 4
			loop head

			mov Value, 0
			jmp done
success:
			mov Value, edx
done:

		};

		return Value;
		*/
	}

	bool Write(void *Value)
	{
		bool Success;
		void **Address = Memory;
		
		for (int i=0; i<BufferSize; i++)
		{
#ifdef _X86_
			if (InterlockedCompareExchange((LONG *) Address, (LONG) Value, 0) == 0) return true;
#else
			if (InterlockedCompareExchange64((LONG64 *) Address, (LONG64) Value, 0) == 0) return true;
#endif			
			Address++;
		}
		
		return false;

		/*
		_asm
		{
			mov ecx, 256
			mov edi, Address		
head:
			mov eax, 0
			mov edx, Value
			LOCK cmpxchg [edi], edx;
			//LOCK XCHG [esi], edx
			//cmp edx,0
			je success
			add edi, 4
			loop head

			mov Success, 0
			jmp done
success:
			mov Success, 1
done:

		};

		return Success;
		*/
	}
};

InterlockedBuffer::InterlockedBuffer(void)
{
	InterlockedIncrement(&BufferCount);
	ZeroMemory(this, sizeof(InterlockedBuffer));

#ifdef BuffCreate
	BuffCreate(this)
#endif
}


class NonOrderedQueue
{
public:
	volatile InterlockedBuffer *ReadBuffer;
	volatile InterlockedBuffer *WriteBuffer;
	bool IsBufferQueue;

	volatile LONG Count;

	void *Read(void);
	void Write(void *Value);

	NonOrderedQueue(void);
	NonOrderedQueue(int Population);

	InterlockedBuffer *NonOrderedQueue::GetWriteBuffer();
};

NonOrderedQueue *BufferQueue = new NonOrderedQueue(32768);

NonOrderedQueue::NonOrderedQueue(int Population)
{
	BufferQueue = this;
	IsBufferQueue = true;

	WriteBuffer = ReadBuffer = new InterlockedBuffer();
	Count = 0;

	for (int i=0; i<Population; i++) Write(new InterlockedBuffer());
}


NonOrderedQueue::NonOrderedQueue(void)
{
	IsBufferQueue = false;

	InterlockedBuffer *B =
		(InterlockedBuffer *)BufferQueue->Read();

	Count = 0;
	B->Next = NULL;
	WriteBuffer = ReadBuffer = B;
}

InterlockedBuffer * GetBuffer(void)
{
	return (InterlockedBuffer *) BufferQueue->Read();
	//return new InterlockedBuffer();
}

void FreeBuffer(InterlockedBuffer *Buffer)
{
	BufferQueue->Write(Buffer);
	//delete Buffer;
}

void *NonOrderedQueue::Read(void)
{
	void *Value = NULL;

	if (Count == 0 && !IsBufferQueue) return NULL;

	do
	{
		InterlockedBuffer *buffer = (InterlockedBuffer *) ReadBuffer;

		Value = buffer->Read();

		if (Value == NULL)
		{
			if (buffer->Next != NULL)
			{
				void *Addr = (void *) &ReadBuffer;
				void *Next = (void *) buffer->Next;

				bool res;

#ifdef _X86_
				res = InterlockedCompareExchange((LONG *) Addr, (LONG) Next, (LONG) buffer) == (LONG) buffer;
#else
				res = InterlockedCompareExchange64((LONG64 *) Addr, (LONG64) Next, (LONG64) buffer) == (LONG64) buffer;
#endif
				/*
				_asm
				{
					mov eax, buffer
					mov ecx, Next
					mov edi, Addr
					LOCK cmpxchg [edi], ecx

					je truth
					mov res, 0
					jmp done
truth:
					mov res, 1
done:
				}
				*/
				
				if (res)
				{
					//buffer->Next = NULL;					
					Sleep(0);
					void *v;
					do
					{
						v = buffer->Read();
						if (v != NULL) Write(v);
					} while (v != NULL);

					FreeBuffer(buffer);					
				}

			} else
			{
				if (IsBufferQueue) 
				{
					InterlockedBuffer *B = new InterlockedBuffer();
					return B;
				}
				return NULL;
			}
		}
	} while (Value == NULL);

	InterlockedDecrement(&Count);
	return Value;
}

InterlockedBuffer *NonOrderedQueue::GetWriteBuffer()
{	
	InterlockedBuffer *B = (InterlockedBuffer *) WriteBuffer;
	InterlockedBuffer *Orig = B;

	while (B->Next != NULL) B = (InterlockedBuffer *) B->Next;

	if (B != Orig)
	{
		void *Addr = &WriteBuffer;
#ifdef _X86_
		InterlockedCompareExchange((LONG *) Addr, (LONG) B, (LONG) Orig);
#else
		InterlockedCompareExchange64((LONG64 *) Addr, (LONG64) B, (LONG64) Orig);
#endif

	}
	
	return B;
}

void NonOrderedQueue::Write(void *Value)
{
//	if (IsBufferQueue) _asm int 3;

	InterlockedIncrement(&Count);

	bool W;

	do
	{
		InterlockedBuffer *B = GetWriteBuffer();

		W = B->Write(Value);
	
		if (!W)
		{
			InterlockedBuffer *Buffer = GetBuffer();
			Buffer->Next = NULL;

			void *Addr = &B->Next;
			void *Old;
			bool res;


	#ifdef _X86_
			res = (InterlockedCompareExchange((LONG *) Addr, (LONG) Buffer, (LONG) 0) == (LONG) 0);
	#else
			res = (InterlockedCompareExchange64((LONG64 *) Addr, (LONG64) Buffer, (LONG64) 0) == (LONG64) 0);
	#endif

					/*
			_asm
			{
				mov eax, 0
				mov ecx, Buffer
				mov edi, Addr
				LOCK cmpxchg [edi], ecx;

				je equal

				mov Result, 0;
				jmp done
		equal:
				mov eax, Addr
				mov Result, eax;
		done:
			};
	*/
			if (!res) 
			{
				FreeBuffer(Buffer);
								
			} else { WriteBuffer = Buffer; }
		} 
	} while (!W);
}
