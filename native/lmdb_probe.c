#include "lmdb.h"
#include <stdio.h>
#include <string.h>
#include <sys/stat.h>

/*
 * Native LMDB self-test for browser-wasm verification.
 * OpenTaiko 0.6.0.107 uses SQLite (Saves.db3), while native liblmdb.a
 * is compiled and linked to satisfy the spec and future 0.7.0 compatibility.
 */
int otk_lmdb_selftest(const char* dir_path) {
    if (!dir_path || !dir_path[0]) dir_path = "/tmp/otk_lmdb_test";
    mkdir(dir_path, 0755);

    MDB_env* env = NULL;
    MDB_dbi dbi = 0;
    MDB_txn* txn = NULL;
    int rc;

    rc = mdb_env_create(&env);
    if (rc != 0) return rc;

    rc = mdb_env_set_mapsize(env, 1024 * 1024);
    if (rc != 0) { mdb_env_close(env); return rc; }

    rc = mdb_env_open(env, dir_path, MDB_NOLOCK | MDB_WRITEMAP, 0644);
    if (rc != 0) {
        /* Fallback without MDB_WRITEMAP */
        rc = mdb_env_open(env, dir_path, MDB_NOLOCK, 0644);
        if (rc != 0) { mdb_env_close(env); return rc; }
    }

    rc = mdb_txn_begin(env, NULL, 0, &txn);
    if (rc != 0) { mdb_env_close(env); return rc; }

    rc = mdb_dbi_open(txn, NULL, 0, &dbi);
    if (rc != 0) { mdb_txn_abort(txn); mdb_env_close(env); return rc; }

    MDB_val key = { .mv_size = 7, .mv_data = (void*)"version" };
    MDB_val val = { .mv_size = 9, .mv_data = (void*)"0.6.0.107" };
    rc = mdb_put(txn, dbi, &key, &val, 0);
    if (rc != 0) { mdb_txn_abort(txn); mdb_env_close(env); return rc; }

    rc = mdb_txn_commit(txn);
    if (rc != 0) { mdb_env_close(env); return rc; }

    rc = mdb_txn_begin(env, NULL, MDB_RDONLY, &txn);
    if (rc != 0) { mdb_env_close(env); return rc; }

    MDB_val out = { 0 };
    rc = mdb_get(txn, dbi, &key, &out);
    int ok = (rc == 0 && out.mv_size == 9 && memcmp(out.mv_data, "0.6.0.107", 9) == 0);
    mdb_txn_abort(txn);
    mdb_dbi_close(env, dbi);
    mdb_env_close(env);

    return ok ? 0 : -99;
}

const char* otk_lmdb_version(void) {
    return mdb_version(NULL, NULL, NULL);
}
