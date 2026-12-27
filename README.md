# Slot Game

<img width="1287" height="719" alt="image" src="https://github.com/user-attachments/assets/0daa8098-0580-4d42-818c-e24835bddca8" />


<img width="1279" height="714" alt="image" src="https://github.com/user-attachments/assets/6beede8b-f3ec-47c8-9a1e-806b361deb93" />


<img width="1286" height="725" alt="image" src="https://github.com/user-attachments/assets/7dc41df0-932b-4d29-a566-ef8b31d6b812" />






OverView

I Made a slot Game Which is Similar to the Older Pokemon style slot machine Games in which random outcome is picked on the center three slots

<img width="972" height="393" alt="image" src="https://github.com/user-attachments/assets/ca076fd1-6086-40ce-9e27-a0b6e8015514" />

<img width="500" height="281" alt="image" src="https://github.com/user-attachments/assets/3de7c257-7b23-484c-bbdd-3862fea416c4" />

# Instructions to Run WebGL Build

Follow The itch.io Link  -> Slot machine Game(https://dhruvgamz.itch.io/its-time-to-gambleeeeeeeeeeeeeeeeeee) 


# Bonus feature 
Added BetMultiplier to make the Bets more intersting and add risk to the Game

 # Thought Process or Approach

 My Appraoch was to create scalable Slot Machine and easier to tweak it through editor 
 so i divided the Actual outcome and connected to the visual outcome 

 To Store Slot Data i used Scriptable Object so i can later tweak it properties or Add new slots
 <img width="542" height="765" alt="image" src="https://github.com/user-attachments/assets/400a8b7f-9088-45df-a463-ffbd288746c2" />

TO Add Slots into the Reel i used 2d array and push the slots inside using for loop
<img width="703" height="349" alt="image" src="https://github.com/user-attachments/assets/9e580876-a497-45ba-839a-ebb2da131a4b" />

 To produce a random outcome i used unity RNG and store it on the outcome slotobjects

 <img width="1109" height="624" alt="image" src="https://github.com/user-attachments/assets/f54b0853-8531-4d4c-a82c-c33ae60aa406" />

 After that i Define its outcome and condition accordingly
 <img width="926" height="696" alt="image" src="https://github.com/user-attachments/assets/474d660b-32e2-4fbb-aacb-a7c9d3361b08" />

 to make the reel scroll i scroll the reel on the rectpositionY and a conidition to make the reel Loop 
 <img width="466" height="181" alt="image" src="https://github.com/user-attachments/assets/1f085e4b-902d-41a9-8d83-8b8b7d5f574b" />

 

to stop the visual symbol on the Outcome symbol i find the closest visual symbol to the outcome and apply its position on to the slotwindow center   
<img width="884" height="678" alt="image" src="https://github.com/user-attachments/assets/21bfa515-78e6-4d45-870d-1b16be6a5157" />

According to outcome i update the credits and payouts for it and define Win condition and lost condition

<img width="1122" height="653" alt="image" src="https://github.com/user-attachments/assets/1a91ea71-d43d-4539-bd8d-ff28f5aea476" />

<img width="1177" height="673" alt="image" src="https://github.com/user-attachments/assets/400990f8-05c0-40c5-a254-935845de1bfb" />

To make the Game Run Faster i used events so i won't have to check on every frame through update function 
<img width="1128" height="620" alt="image" src="https://github.com/user-attachments/assets/a142704f-79fb-4308-822e-e5207b48ad95" />

<img width="1126" height="642" alt="image" src="https://github.com/user-attachments/assets/cd42ff04-c8be-478e-9918-38777bb0b2aa" />

to Apply animation on UI i used "DotTween" so it won't have run every frame and can run smoothly 

<img width="1178" height="685" alt="image" src="https://github.com/user-attachments/assets/d1eb6883-a2fb-4793-9d7c-c93d06967610" />


to make the UI faster i seprated UI Canvas according to their responsibility so it won't have to run every frame when credits or vfx is working on the UI Canvas  
<img width="971" height="745" alt="image" src="https://github.com/user-attachments/assets/5526b73d-821a-4ecb-9d59-f86422e194a0" />



 


 

 







  
