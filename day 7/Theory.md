# are heading 
## means sub heading
in below

Asynchronus Progamming ANd json IN c#

1 -Asynschronus Programming
- performs operation without blocking the callng thread during async Operation
- imporoves applicaiton Responsivenes .
- comnly used for ap calls ,operatons and file handling

2 json(javascript object notation)
- a lightweight data interchnage
- use to exchnage strctueed info between result 





# What is synchronous prgramming
a synchronus prograsmming is model whihc perofrms operaton sequantially


characterstics
- statements execute in sequence
- bloakcing operan hold the calling thread.
- long running operation can resuce applicn resoponisivenes
resources 






# what is asynchronous ?
- a models that allow an applicatipon  to insitate an operaton and continue with other work while waiting for the task to complete without blocking th e calling thread during asynchronous I/O.

applicaiton - api communication ,database queries, file operation, cloud service communication, networkd request


# comparison table
synchronous - opration execute sequetially
(- gpt add here more points )
asynchronous - operaton can suspend and resume
(- gpt add more points here)

add important understadning here - 



# what is a thread ?
A THREAD is the smallest unit of wxecution that can be scheduled by an operating system within a process

- key concept
1. a proces can contain multiple thread
2. thread execture applicaitton insturciton
3. threads share process memory.
4. blockni a thread prevents oter network
5. applicn uses thread to exectue rtask and maintain the responsiveness

# add here threads vs asynschronnous programming


key take away
async and multithread are related topics/ concept but they are not same.




# what is task and task <T> in c# ?
write here answer.


## task 
- represent an asychronous opertion that does not return a value.
{
    public async Task ProcessAsync() {await Task.Delay(1000);}


}

## Task<T>
represent an Asynchronous opeartion that return a value of type T.
{
    add example of code snippet
}


add key points 




# HOW async/Await work iinternally?
defination -

execution flow-

important concept -


## common mistakes in async/ await
* dont use task.result method in code{
    ADD code snippet of using and non using the method.
}

- add - common mistakes.
 using .resuk=lt or .wait
 using async void form methods.
assuming async automaticall creates new threads.

- add best practices.
    use async and await 
    prefer task<T>
    use asynch in ending


##  return type in asynchronous methods.
--- content --- 



above ^ is the part of all asynachronous  and all



# JSON
    jSON  is a lightweight , text - based data interchnage format use to store and exchnage sturcutred data between application.

- key characterstics
    --add here --

- where is JSON used ?
    -- add content here --

example -  add here a json example code snippet of json object and json array.

## data types in JSON
- string - text enclosein double quotes                ---example---
- number - integer or decimal no.                      ---example---
- boolean - logical value                              ---example---
- null - represnet no value                            ---example---
- object - collection of key-value pairs.              ---example---
- array - odered collection of values                  ---example---

## JSON vs XML
add a table of features, json , xml
feature i give and now on basis of these make table of json and xml diffrences
- features -
strucutre
readability 
data size
parsing
sata size
common use


tag - xml and json should be consistent.


# WHAT is serialization?
defination - converting an obj or data structure into a  format that can be stored or transmitted  in C# , jSON Serialization Converts boj into a json formatted strings and deserialization convert a json string back into an  object

Why required?
- to send applicaiton through apis
- to store the obj in files
- to exhcnae  information between application
- to transfer structured data over a netwrok

add table here - add 5 (difference bwettwee serialization and deserialization) 

here add another table of Api AND purpose
APi                                     pupose - serialization and deserialiaatio
jsonSerializer                                  - convert an object into  json            
serialize()                                     -
deserialized()                                  -
json document
jsonelement
jsonserializerOption

## package name - newtonsoft  , on nuget.org ##

example - using System.text,json;


# Async/Await and JSON in Modern Application

How they work together
1. application sends an synchronous http request
2. server processes request and return a response 
3. response commonly contains json data
4. applicn reads the reponse asynchronously
5. json data is deserialied into c# objecs 
6. application uses the resulting object 


- explain sencarios : student mamagement app
1. Frontend Request stueent  details form bakckend 
2.add here more point like 5

key takeaways- --content--.


# - linq to JSON
