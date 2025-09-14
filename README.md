# GeoMaster API

API RESTful (.NET 8 / ASP.NET Core) para cálculos geométricos 2D e 3D e validações de contenção entre formas.

**Swagger (local):** http://localhost:5000/swagger/index.html  

---

## 👥 Equipe
- Beatriz Ferreira Cruz — RM555698  
- Gabrielly Campos Macedo — RM558962  
- Fernando Henrique Vilela Aguiar — RM557525  

---

## ▶️ Como executar
```bash
dotnet restore
dotnet build
dotnet run
```

Acesse o Swagger em: **http://localhost:5000/swagger/index.html**

---

## 📌 Endpoints disponíveis
- `POST /api/v1/calculos/area`
- `POST /api/v1/calculos/perimetro`
- `POST /api/v1/calculos/volume`
- `POST /api/v1/calculos/area-superficial`
- `POST /api/v1/validacoes/forma-contida`

---

## 🧪 Exemplos de Payloads por endpoint

### `POST /api/v1/calculos/area`
Cálculo da **área** de um círculo:  
```json
{ "type": "circulo", "raio": 5 }
```
Cálculo da **área** de um retângulo:  
```json
{ "type": "retangulo", "largura": 3, "altura": 4 }
```

---

### `POST /api/v1/calculos/perimetro`
Cálculo do **perímetro** de um retângulo:  
```json
{ "type": "retangulo", "largura": 10, "altura": 3 }
```

---

### `POST /api/v1/calculos/volume`
Cálculo do **volume** de uma esfera:  
```json
{ "type": "esfera", "raio": 2.5 }
```

---

### `POST /api/v1/calculos/area-superficial`
Cálculo da **área superficial** de uma esfera:  
```json
{ "type": "esfera", "raio": 2 }
```

---

### `POST /api/v1/validacoes/forma-contida`
Verificar se um círculo de raio 5 cabe dentro de um retângulo 10x10:  
```json
{
  "externa": { "type": "retangulo", "largura": 10, "altura": 10 },
  "interna": { "type": "circulo", "raio": 5 }
}
```

---

## 📖 Regras e Observações
- Todos os payloads devem conter um campo obrigatório `"type"` indicando a forma (`"circulo"`, `"retangulo"`, `"esfera"`).  
- Todas as propriedades numéricas devem ser **maiores que 0**. Caso contrário, retorna **400 Bad Request** com mensagem clara.  
- O serviço desserializa dinamicamente para a classe correspondente (via atributo `ShapeAttribute` ou nome da classe).  
- O endpoint de contenção implementa os seguintes casos:
  - **Círculo em retângulo** (diâmetro ≤ menor lado do retângulo)  
  - **Retângulo em círculo** (meia-diagonal ≤ raio)  
  - **Retângulo em retângulo** (com ou sem rotação simples)  
  - **Círculo em círculo**  
  - **Esfera em esfera**  
- Para pares não implementados, retorna **400 Bad Request** com mensagem explicativa.  

---

## ✅ Boas práticas aplicadas
- **SOLID**:
  - **SRP** e **ISP** → Interfaces segregadas para 2D (`ICalculos2D`) e 3D (`ICalculos3D`).  
  - **OCP** → Formas descobertas dinamicamente via atributo (`ShapeAttribute`).  
  - **DIP** → Controllers dependem da abstração `ICalculadoraService`.  
- **DTOs tipados com Data Annotations** (`[Required]`, `[Range]`) → validação automática + schemas ricos no Swagger.  
- **Tratamento de erros consistente** → `400` para erros de validação/dados, `500` para exceções internas.  
- **Documentação Swagger**:
  - XML comments (`<summary>`, `<remarks>`)  
  - `[ProducesResponseType]` para documentar respostas (200, 400, 500)  
- **Clean Code**: nomes claros, métodos curtos, sem `switch`/`if` encadeados para escolher a forma.  

---

## 📌 Status do desafio final
- **Implementado ✅**  
- Casos suportados: círculo↔círculo, retângulo↔retângulo, círculo→retângulo, retângulo→círculo, esfera↔esfera.  
- Casos não listados retornam **400 Bad Request** com mensagem explicativa.  
