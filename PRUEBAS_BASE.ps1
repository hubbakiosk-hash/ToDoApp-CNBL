# Ejecutar en PowerShell con la API iniciada en http://localhost:5080
$uri = 'http://localhost:5080/api/TodoItems'
$created = Invoke-RestMethod -Uri $uri -Method Post -ContentType 'application/json' -Body '{"title":"Tarea de prueba","isComplete":false}'
$created | ConvertTo-Json
Invoke-RestMethod -Uri $uri -Method Get | ConvertTo-Json -Depth 5
$updated = Invoke-RestMethod -Uri "$uri/$($created.id)" -Method Put -ContentType 'application/json' -Body '{"title":"Tarea editada","isComplete":true}'
$updated | ConvertTo-Json
Invoke-RestMethod -Uri "$uri/$($created.id)" -Method Delete
