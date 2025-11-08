namespace SimpleMDB
{         
    public class Result<T>
    {
       public bool IsValid {get;set;}
       public T? Value {get;set;}
       public Exception? Error {get;set;}

       public Result(T value)
         {
              IsValid = true;
              Value = value;
         }

         public Result(Exception error)
            {
                  IsValid = false;
                  Error = error;
            }
        
    }
}

