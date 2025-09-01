/*
1. in program.cs : 
    - builder.Services.AddSignalR();
    - app.MapHub<ChatHub>("/chat");
2. Create ChatHub : Hub
3. Create UI For Chat -> Index.cshtml
4. in UI -> Index.cshtml
    - define connection
    - start connection
    - define fun consume service
    - define callback fun
5. right-click on project -> add -> Client -> client side library 
    - providor : unpkg
    - library : @microsoft/signalr@8.0.0
 */