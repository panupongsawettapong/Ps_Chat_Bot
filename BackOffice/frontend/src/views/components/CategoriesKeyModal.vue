<template>
  <div class="modal-backdrop" v-if="visible">
    <div class="modal d-block" tabindex="-1">
      <div class="modal-dialog" role="document">
        <div class="modal-content">

          <!-- Header -->
          <div class="modal-header">
            <h5 class="modal-title">กำหนดคำหลักที่เกี่ยวข้องกับแต่ละหมวดหมู่</h5>
            <button type="button" class="close" @click="closeModal">
              <span aria-hidden="true">&times;</span>
            </button>
          </div>

          <!-- Form -->
          <form @submit.prevent="submitForm">
            <div class="modal-body">

              <!-- Category -->
              <div class="mb-3">
                <label>หมวดหมู่ของปัญหา</label>
                <select class="form-select" v-model="formData.question_Type" required>
                  <option disabled value>- กรุณาเลือกประเภทคำถาม -</option>
                  <option value="สมัครงาน">สมัครงาน</option>
                  <option value="คุณภาพ/มาตรฐาน">คุณภาพ/มาตรฐาน</option>
                  <option value="ข้อมูลทั่วไป">ข้อมูลทั่วไป</option>
                  <option value="อื่นๆ">อื่นๆ</option>
                </select>
              </div>

              <!-- Keywords -->
              <div class="mb-3">
                <div class="form-group" @click="$refs.tagInput.focus()">
                  <label class="block mb-2 font-semibold text-gray-700">Keywords</label>
                  <div
                    class="form-control d-flex flex-wrap align-items-center gap-2 py-2"
                    style="min-height: 50px;"
                  >
                    <span
                      v-for="(tag, index) in tags"
                      :key="index"
                      class="badge text-white rounded-pill px-3 py-2 d-flex align-items-center"
                      style="background-color: #502d1e;"
                    >
                      {{ tag }}
                      <button
                        @click="removeTag(index)"
                        type="button"
                        class="btn-close btn-close-white btn-sm ms-2"
                        aria-label="Remove"
                      ></button>
                    </span>

                    <input
                      ref="tagInput"
                      v-model="input"
                      @keydown.enter.prevent="addTag"
                      @keydown.tab.prevent="addTag"
                      @keydown="handleKey"
                      class="border-0 flex-grow-1 form-control-sm"
                      placeholder="พิมพ์ keyword แล้วกด Enter หรือ ,"
                      style="min-width: 120px; outline: none; box-shadow: none;"
                    />
                  </div>
                  <small class="form-text text-muted">
                    พิมพ์หลายคำได้ เช่น “แรงดัน, boiler, ไอน้ำ”
                  </small>
                </div>
              </div>

            </div>

            <!-- Footer -->
            <div class="modal-footer">
              <button type="button" class="btn btn-secondary" @click="closeModal">
                Close
              </button>
              <button type="submit" class="btn btn-primary">
                Save changes
              </button>
            </div>
          </form>

        </div>
      </div>
    </div>
  </div>
</template>

<script>
import axios from "axios";

axios.defaults.baseURL = "https://localhost:5275/api";

export default {
  props: ["visible", "editId"],
  emits: ["done"],
  data() {
    return {
      formData: {
        question_Type: "",
        question_Title: "",
        question_Detail: "",
        user_Name: "",
        user_Contact: "",
        priority: "",
        source_Channel: "",
        status: "new",
      },
      input: "",
      tags: [],
    };
  },
  watch: {
    editId: {
      immediate: true,
      handler(newId) {
        if (newId) {
          this.loadData(newId);
        } else {
          this.resetForm();
        }
      },
    },
  },
  methods: {
    addTag() {
      const newTag = this.input.trim().replace(/,$/, "");
      if (newTag && !this.tags.includes(newTag)) {
        this.tags.push(newTag);
      }
      this.input = "";
    },
    removeTag(index) {
      this.tags.splice(index, 1);
    },
    handleKey(e) {
      if (e.key === ",") {
        e.preventDefault();
        this.addTag();
      }
    },
    async loadData(editId) {
      try {
        const res = await axios.get(`/Questions/${editId}`);
        this.formData = res.data;
        if (res.data.question_Detail) {
          this.tags = res.data.question_Detail.split(",").map(t => t.trim());
        }
      } catch (err) {
        console.error("โหลดข้อมูลผิดพลาด:", err);
        alert("ไม่สามารถโหลดข้อมูลได้");
      }
    },
    resetForm() {
      this.formData = {
        question_Type: "",
        question_Title: "",
        question_Detail: "",
        user_Name: "",
        user_Contact: "",
        priority: "",
        source_Channel: "",
        status: "new",
      };
      this.tags = [];
      this.input = "";
    },
    async submitForm() {
      try {
        this.formData.question_Detail = this.tags.join(",");

        if (this.editId) {
          await axios.put(`/Questions/${this.editId}`, this.formData);
          alert("แก้ไขข้อมูลเรียบร้อย");
        } else {
          await axios.post("/Questions", this.formData);
          alert("บันทึกข้อมูลใหม่เรียบร้อย");
        }

        this.$emit("done");
      } catch (error) {
        console.error("เกิดข้อผิดพลาดในการบันทึก:", error);
        alert("เกิดข้อผิดพลาดในการบันทึกข้อมูล");
      }
    },
    closeModal() {
      this.$emit("done");
    },
  },
};
</script>

<style scoped>
.modal-backdrop {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background-color: rgba(0, 0, 0, 0.5);
  z-index: 1050;
}

label {
  display: block;
  text-align: left;
}
</style>
