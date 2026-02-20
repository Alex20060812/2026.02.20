import Mysql from 'mysql2/promise';
import express from 'express';

const app = express();
app.use(express.json());
const port = 3000;


const dbConfig = {
  host: 'localhost',
    user: 'root',
    password: '',
    database: 'ingatlan'
};

app.get('/api/ingatlan', async (req, res) => {
    try {
        const connection = await Mysql.createConnection(dbConfig);
        const [rows] = await connection.execute('SELECT * FROM realestates');
        await connection.end();
        res.json(rows);
    }
    catch (error) {
        console.error('Error fetching data:', error);
        res.status(500).json({ error: 'Internal Server Error' });
    }
});

app.post('/api/ingatlan', async (req, res) => {
    console.log('Received POST request with body:', req.body);
    try {
        const { categoryId,sellerId,description,createAt,freeofcharge,imageUrl,area,rooms,floors,latlong } = req.body;
        const connection = await Mysql.createConnection(dbConfig);
        const [result] = await connection.execute(
            'INSERT INTO `realestates` (`categoryId`, `sellerId`, `description`, `createAt`, `freeofcharge`, `imageUrl`, `area`, `rooms`, `floors`, `latlong`) VALUES  (?, ?, ?, ?, ?, ?, ?, ?, ?, ?)',
            [categoryId,sellerId,description,createAt,freeofcharge,imageUrl,area,rooms,floors,latlong]
        );
        await connection.end();
        res.status(201).json({ id: result.insertId, categoryId,sellerId,description,createAt,freeofcharge,imageUrl,area,rooms,floors,latlong });
    }
    catch (error) {
        console.error('Error inserting data:', error);
        res.status(500).json({ error: 'Internal Server Error' });
    }
});
app.delete('/api/ingatlan/:id', async (req, res) => {
    const { id } = req.params;
    try {
        const connection = await Mysql.createConnection(dbConfig);
        const [result] = await connection.execute('DELETE FROM `realestates` WHERE id = ?', [id]);
        await connection.end();
        if (result.affectedRows === 0) {
            res.status(404).json({ error: 'Ingatlan not found' });
        } else {
            res.json({ message: 'Ingatlan deleted successfully' });
        }
    }
    catch (error) {
        console.error('Error deleting data:', error);
        res.status(500).json({ error: 'Internal Server Error' });
    }
});
app.listen(port, () => {
    console.log(`Server is running on http://localhost:${port}`);
});