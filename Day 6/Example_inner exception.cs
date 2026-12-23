// example - inner exception 
try
{
    int.Parse("abc");

}
catch (formatExceptionex)
{
    
    throw new InvalidOperationException("failrd to load user age",ex);

}



