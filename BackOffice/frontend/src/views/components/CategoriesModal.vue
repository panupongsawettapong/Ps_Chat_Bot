<template>
  <div class="modal-backdrop" v-if="visible">
    <div class="modal d-block" tabindex="-1">
      <div class="modal-dialog" role="document">
        <div class="modal-content">
          <div class="modal-header">
            <h5 class="modal-title" id="exampleModalLabel">กำหนดคำหลักที่เกี่ยวข้องกับแต่ละหมวดหมู่</h5>
            <button type="button" class="close" @click="closeModal">
              <span aria-hidden="true">&times;</span>
            </button>
          </div>
          <form @submit.prevent="submitForm">
            <div class="modal-body">
              <div v-if="errorMessage" class="alert alert-danger text-white" role="alert">
                {{ errorMessage }}
              </div>
              <div class="mb-3">
                <label>categories – หมวดหมู่ของปัญหา</label>
                <input v-model="formData.name" type="text" class="form-control" id="exampleFormControlInput1"
                  placeholder="เช่น การจัดส่ง,สินค้าม,ร้องเรียน,ทั่วไป" required>
              </div>
            </div>
            <div class="modal-footer">
              <button type="button" class="btn btn-secondary" @click="closeModal">Close</button>
              <button type="submit" class="btn btn-primary">Save changes</button>
            </div>
          </form>
          <p v-if="status">{{ status }}</p>
        </div>
      </div>
    </div>
  </div>
</template>


<script>
import axios from 'axios'

export default {
  props: ['visible', 'editId'],
  emits: ['done'],
  data() {
    return {
      formData: {
        Name: '',
        isActive: true
      },
      errorMessage: "", // ข้อความแจ้งเตือนสวย ๆ
      status: "",
    }
  },
  watch: {
    // ดึงข้อมูลจาก backend เมื่อ editId เปลี่ยน
    editId: {
      immediate: true,
      handler(newId) {
        if (newId) {
          this.loadData(newId)
        } else {
          this.resetForm()
        }
        this.errorMessage = ""; // เคลียร์ error ทุกครั้งที่เปิด modal ใหม่
      }
    }
  },
  methods: {
    async loadData(id) {
      try {
        const res = await axios.get(`https://localhost:5275/api/Category/${id}`)
        this.formData = res.data
      } catch (err) {
        console.error('โหลดข้อมูลผิดพลาด:', err)
        alert('ไม่สามารถโหลดข้อมูลได้')
      }
    },
    resetForm() {
      this.formData = {
        Name: '',
        isActive: true
      }
      this.errorMessage = "";
    },
    async submitForm() {
      this.errorMessage = ""; // เคลียร์ข้อความ error ก่อน submit
      try {
        if (this.editId) {
          // แก้ไขข้อมูล
          await axios.put('https://peppy-tiramisu-91f4be.netlify.app/api/Category/${this.editId}', this.formData)
          alert('แก้ไขข้อมูลเรียบร้อย')
        } else {
          // เพิ่มข้อมูลใหม่
          await axios.post('https://peppy-tiramisu-91f4be.netlify.app/api/Category', this.formData)
          alert('บันทึกข้อมูลใหม่เรียบร้อย')
        }
        this.resetForm()
        this.$emit('done') // ปิด modal
      } catch (error) {
        if (error.response && error.response.status === 409) {
          this.errorMessage = "ข้อมูลซ้ำ: ชื่อหมวดหมู่นี้มีอยู่แล้ว กรุณาใช้ชื่ออื่น";
        } else {
          console.error("เกิดข้อผิดพลาดในการบันทึก:", error);
          this.errorMessage = "เกิดข้อผิดพลาดในการบันทึกข้อมูล";
        }

        // ซ่อนข้อความแจ้งเตือนอัตโนมัติหลัง 3 วินาที
        setTimeout(() => {
          this.errorMessage = "";
        }, 3000);
      }
    },
    closeModal() {
      this.resetForm();
      this.$emit('done')
    }
  }
}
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
