require("dotenv").config({ path: __dirname + "/.env_sample" });

/**
 * @type { Object.<string, import("knex").Knex.Config> }
 */
module.exports = {
  development: {
    client: "postgresql",
    connection: {
      host: `${process.env.POSTGRES_HOST}`,
      port: `${process.env.POSTGRES_PORT}`,
      database: `${process.env.POSTGRES_DB}`,
      user: `${process.env.POSTGRES_USER}`,
      password: `${process.env.POSTGRES_PASSWORD}`,
    },
    migrations: {
      tableName: "knex_migrations",
    },
  },
};
