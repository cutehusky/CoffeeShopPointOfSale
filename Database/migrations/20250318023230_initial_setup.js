const { readFileSync } = require("fs");

import("fs")
/**
 * @param { import("knex").Knex } knex
 * @returns { Promise<void> }
 */
exports.up = async function (knex) {
    var sqlCode = readFileSync("./pos.sql").toString();
    // console.log(sqlCode);
    await knex.raw(sqlCode);
};

/**
 * @param { import("knex").Knex } knex
 * @returns { Promise<void> }
 */
exports.down = function (knex) {

};
