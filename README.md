# Rhino9MaterialBug

In this repo I demonstrate a problem that started happening with our materials in Rhino 9. 
When certain materials are first assigned to objects in a display conduit, it appears that they do not display properly. After a very brief amount of time, the texture cache picks up this new environment mapping and the object is then displayed properly.
To recreate this, load this plugin and run the "MaterialSphere" command.
It should look like the following:
https://github.com/user-attachments/assets/f80d99e2-e776-4da1-9697-1dcdcf3de71c

There is a second command, SphereNumberTwo, that shows with a different environment mapping the object displays perfectly fine. 
This difference may be due to the size difference of the two environment maps, I am unsure. 
