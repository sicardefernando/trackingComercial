importScripts('https://cdnjs.cloudflare.com/ajax/libs/xlsx/0.18.5/xlsx.full.min.js');

self.onmessage = function (e) {
    try {
        const { data, sheetName } = e.data;

        const workbook = XLSX.read(data, { type: 'array' });
        const sheet = workbook.Sheets[sheetName];

        if (!sheet) {
            self.postMessage({ error: "No se encontró la hoja '" + sheetName + "'" });
            return;
        }

        const rawData = XLSX.utils.sheet_to_json(sheet, { defval: "" });

        const jsonData = rawData.map(row => ({
            AnioMes: row["MesAJ"],
            Producto: row["LE"],
            Cliente: row["CLIENTE2"],
            Venta: row["PRECIO USD"]
        }));

        self.postMessage({ jsonData });
    } catch (err) {
        self.postMessage({ error: err.message });
    }
};
