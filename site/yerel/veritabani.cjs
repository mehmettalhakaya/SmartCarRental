'use strict';

const mysql = require('mysql2/promise');

module.exports = function havuz() {
  const password = process.env.SCR_DB_PASSWORD;
  if (!password) throw Error('Yerel veritabanı parolası eksik.');
  return mysql.createPool({
    host: '127.0.0.1', port: 33078, database: 'arac_kiralama', user: 'smartcar',
    password, connectionLimit: 5, charset: 'utf8mb4',
    // MySQL 8 ilk oturum açılışı. Bu havuz yalnızca 127.0.0.1'e bağlanır.
    allowPublicKeyRetrieval: true
  });
};
